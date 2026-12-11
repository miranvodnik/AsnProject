//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule finalizer-declaration
	//

	[DataContract]
	public class	finalizer_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule finalizer-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule finalizer-declaration
		{
			g_finalizer_declaration_1 = 1,	// attributes-optional '~' identifier '(' ')' finalizer-body

			g_finalizer_declaration_2 = 2,	// attributes-optional extern unsafe-modifier-optional '~' identifier '(' ')' finalizer-body

			g_finalizer_declaration_3 = 3,	// attributes-optional unsafe-modifier extern-optional '~' identifier '(' ')' finalizer-body

		};
		#endregion
		#region production markers associated with the syntax rule finalizer-declaration

		// markers associated with production: finalizer-declaration -> attributes-optional '~' identifier '(' ')' finalizer-body

		public enum production_marker_1 : ushort
		{
			m_attributes_optional,
			m_identifier,
			m_finalizer_body,
			final
		};

		// markers associated with production: finalizer-declaration -> attributes-optional extern unsafe-modifier-optional '~' identifier '(' ')' finalizer-body

		public enum production_marker_2 : ushort
		{
			m_attributes_optional,
			m_unsafe_modifier_optional,
			m_identifier,
			m_finalizer_body,
			final
		};

		// markers associated with production: finalizer-declaration -> attributes-optional unsafe-modifier extern-optional '~' identifier '(' ')' finalizer-body

		public enum production_marker_3 : ushort
		{
			m_attributes_optional,
			m_unsafe_modifier,
			m_extern_optional,
			m_identifier,
			m_finalizer_body,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule finalizer-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule finalizer-declaration

		//
		// Constructor associated with the following production(s)
		// finalizer-declaration -> attributes-optional '~' identifier '(' ')' finalizer-body

		//

		public finalizer_declaration (attributes_optional p_attributes_optional, SyntaxTreeToken p_token, identifier p_identifier, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2, finalizer_body p_finalizer_body) : base ((uint) ProductionID._finalizer_declaration_ID, (uint) production_kind.g_finalizer_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_inv_op = p_token;
			children[2] = m_identifier = p_identifier;
			children[3] = m_lrb = p_token_1;
			children[4] = m_rrb = p_token_2;
			children[5] = m_finalizer_body = p_finalizer_body;
		}

		//
		// Constructor associated with the following production(s)
		// finalizer-declaration -> attributes-optional extern unsafe-modifier-optional '~' identifier '(' ')' finalizer-body

		//

		public finalizer_declaration (attributes_optional p_attributes_optional, SyntaxTreeToken p_token, unsafe_modifier_optional p_unsafe_modifier_optional, SyntaxTreeToken p_token_1, identifier p_identifier, SyntaxTreeToken p_token_2, SyntaxTreeToken p_token_3, finalizer_body p_finalizer_body) : base ((uint) ProductionID._finalizer_declaration_ID, (uint) production_kind.g_finalizer_declaration_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 8);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_extern = p_token;
			children[2] = m_unsafe_modifier_optional = p_unsafe_modifier_optional;
			children[3] = m_inv_op = p_token_1;
			children[4] = m_identifier = p_identifier;
			children[5] = m_lrb = p_token_2;
			children[6] = m_rrb = p_token_3;
			children[7] = m_finalizer_body = p_finalizer_body;
		}

		//
		// Constructor associated with the following production(s)
		// finalizer-declaration -> attributes-optional unsafe-modifier extern-optional '~' identifier '(' ')' finalizer-body

		//

		public finalizer_declaration (attributes_optional p_attributes_optional, unsafe_modifier p_unsafe_modifier, extern_optional p_extern_optional, SyntaxTreeToken p_token, identifier p_identifier, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2, finalizer_body p_finalizer_body) : base ((uint) ProductionID._finalizer_declaration_ID, (uint) production_kind.g_finalizer_declaration_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 8);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_unsafe_modifier = p_unsafe_modifier;
			children[2] = m_extern_optional = p_extern_optional;
			children[3] = m_inv_op = p_token;
			children[4] = m_identifier = p_identifier;
			children[5] = m_lrb = p_token_1;
			children[6] = m_rrb = p_token_2;
			children[7] = m_finalizer_body = p_finalizer_body;
		}

		public finalizer_declaration () { }

		// Copy constructor

		public finalizer_declaration (finalizer_declaration p_finalizer_declaration) : base (p_finalizer_declaration.id, p_finalizer_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_finalizer_declaration.appInfo;
			switch ((production_kind) p_finalizer_declaration.kind)
			{
				case production_kind.g_finalizer_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
					if ((children [0] = m_attributes_optional = (p_finalizer_declaration.m_attributes_optional != null) ? new attributes_optional (p_finalizer_declaration.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_inv_op = (p_finalizer_declaration.m_inv_op != null) ? new SyntaxTreeToken (p_finalizer_declaration.m_inv_op) : null) != null) m_inv_op.parent = this;
					if ((children [2] = m_identifier = (p_finalizer_declaration.m_identifier != null) ? new identifier (p_finalizer_declaration.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [3] = m_lrb = (p_finalizer_declaration.m_lrb != null) ? new SyntaxTreeToken (p_finalizer_declaration.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [4] = m_rrb = (p_finalizer_declaration.m_rrb != null) ? new SyntaxTreeToken (p_finalizer_declaration.m_rrb) : null) != null) m_rrb.parent = this;
					if ((children [5] = m_finalizer_body = (p_finalizer_declaration.m_finalizer_body != null) ? new finalizer_body (p_finalizer_declaration.m_finalizer_body) : null) != null) m_finalizer_body.parent = this;
					break;
				case production_kind.g_finalizer_declaration_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 8);
					if ((children [0] = m_attributes_optional = (p_finalizer_declaration.m_attributes_optional != null) ? new attributes_optional (p_finalizer_declaration.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_extern = (p_finalizer_declaration.m_extern != null) ? new SyntaxTreeToken (p_finalizer_declaration.m_extern) : null) != null) m_extern.parent = this;
					if ((children [2] = m_unsafe_modifier_optional = (p_finalizer_declaration.m_unsafe_modifier_optional != null) ? new unsafe_modifier_optional (p_finalizer_declaration.m_unsafe_modifier_optional) : null) != null) m_unsafe_modifier_optional.parent = this;
					if ((children [3] = m_inv_op = (p_finalizer_declaration.m_inv_op != null) ? new SyntaxTreeToken (p_finalizer_declaration.m_inv_op) : null) != null) m_inv_op.parent = this;
					if ((children [4] = m_identifier = (p_finalizer_declaration.m_identifier != null) ? new identifier (p_finalizer_declaration.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [5] = m_lrb = (p_finalizer_declaration.m_lrb != null) ? new SyntaxTreeToken (p_finalizer_declaration.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [6] = m_rrb = (p_finalizer_declaration.m_rrb != null) ? new SyntaxTreeToken (p_finalizer_declaration.m_rrb) : null) != null) m_rrb.parent = this;
					if ((children [7] = m_finalizer_body = (p_finalizer_declaration.m_finalizer_body != null) ? new finalizer_body (p_finalizer_declaration.m_finalizer_body) : null) != null) m_finalizer_body.parent = this;
					break;
				case production_kind.g_finalizer_declaration_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 8);
					if ((children [0] = m_attributes_optional = (p_finalizer_declaration.m_attributes_optional != null) ? new attributes_optional (p_finalizer_declaration.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_unsafe_modifier = (p_finalizer_declaration.m_unsafe_modifier != null) ? new unsafe_modifier (p_finalizer_declaration.m_unsafe_modifier) : null) != null) m_unsafe_modifier.parent = this;
					if ((children [2] = m_extern_optional = (p_finalizer_declaration.m_extern_optional != null) ? new extern_optional (p_finalizer_declaration.m_extern_optional) : null) != null) m_extern_optional.parent = this;
					if ((children [3] = m_inv_op = (p_finalizer_declaration.m_inv_op != null) ? new SyntaxTreeToken (p_finalizer_declaration.m_inv_op) : null) != null) m_inv_op.parent = this;
					if ((children [4] = m_identifier = (p_finalizer_declaration.m_identifier != null) ? new identifier (p_finalizer_declaration.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [5] = m_lrb = (p_finalizer_declaration.m_lrb != null) ? new SyntaxTreeToken (p_finalizer_declaration.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [6] = m_rrb = (p_finalizer_declaration.m_rrb != null) ? new SyntaxTreeToken (p_finalizer_declaration.m_rrb) : null) != null) m_rrb.parent = this;
					if ((children [7] = m_finalizer_body = (p_finalizer_declaration.m_finalizer_body != null) ? new finalizer_body (p_finalizer_declaration.m_finalizer_body) : null) != null) m_finalizer_body.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "finalizer_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new finalizer_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attributes_optional?.Dispose ();
			m_inv_op?.Dispose ();
			m_identifier?.Dispose ();
			m_lrb?.Dispose ();
			m_rrb?.Dispose ();
			m_finalizer_body?.Dispose ();
			m_extern?.Dispose ();
			m_unsafe_modifier_optional?.Dispose ();
			m_unsafe_modifier?.Dispose ();
			m_extern_optional?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule finalizer-declaration

		// Content changing function(s) associated with production(s) of syntax rule finalizer-declaration

		//
		// Content changing function associated with following production(s)
		// finalizer-declaration -> attributes-optional '~' identifier '(' ')' finalizer-body

		//

		public void change(attributes_optional p_attributes_optional, SyntaxTreeToken p_token, identifier p_identifier, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2, finalizer_body p_finalizer_body)
		{
			_init ();
			this.kind = (uint) production_kind.g_finalizer_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_inv_op = p_token;
			children [2] = m_identifier = p_identifier;
			children [3] = m_lrb = p_token_1;
			children [4] = m_rrb = p_token_2;
			children [5] = m_finalizer_body = p_finalizer_body;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// finalizer-declaration -> attributes-optional extern unsafe-modifier-optional '~' identifier '(' ')' finalizer-body

		//

		public void change(attributes_optional p_attributes_optional, SyntaxTreeToken p_token, unsafe_modifier_optional p_unsafe_modifier_optional, SyntaxTreeToken p_token_1, identifier p_identifier, SyntaxTreeToken p_token_2, SyntaxTreeToken p_token_3, finalizer_body p_finalizer_body)
		{
			_init ();
			this.kind = (uint) production_kind.g_finalizer_declaration_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 8);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_extern = p_token;
			children [2] = m_unsafe_modifier_optional = p_unsafe_modifier_optional;
			children [3] = m_inv_op = p_token_1;
			children [4] = m_identifier = p_identifier;
			children [5] = m_lrb = p_token_2;
			children [6] = m_rrb = p_token_3;
			children [7] = m_finalizer_body = p_finalizer_body;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// finalizer-declaration -> attributes-optional unsafe-modifier extern-optional '~' identifier '(' ')' finalizer-body

		//

		public void change(attributes_optional p_attributes_optional, unsafe_modifier p_unsafe_modifier, extern_optional p_extern_optional, SyntaxTreeToken p_token, identifier p_identifier, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2, finalizer_body p_finalizer_body)
		{
			_init ();
			this.kind = (uint) production_kind.g_finalizer_declaration_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 8);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_unsafe_modifier = p_unsafe_modifier;
			children [2] = m_extern_optional = p_extern_optional;
			children [3] = m_inv_op = p_token;
			children [4] = m_identifier = p_identifier;
			children [5] = m_lrb = p_token_1;
			children [6] = m_rrb = p_token_2;
			children [7] = m_finalizer_body = p_finalizer_body;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule finalizer-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attributes_optional != null) && m_attributes_optional.checkInclusion (element) ||
				(m_inv_op != null) && m_inv_op.checkInclusion (element) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				(m_finalizer_body != null) && m_finalizer_body.checkInclusion (element) ||
				(m_extern != null) && m_extern.checkInclusion (element) ||
				(m_unsafe_modifier_optional != null) && m_unsafe_modifier_optional.checkInclusion (element) ||
				(m_unsafe_modifier != null) && m_unsafe_modifier.checkInclusion (element) ||
				(m_extern_optional != null) && m_extern_optional.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule finalizer-declaration

		//
		// emit production tree node associated with any production of syntax rule finalizer-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_finalizer_declaration_1:
					// emit syntax tree node associated with production
					// finalizer-declaration: attributes-optional '~' identifier '(' ')' finalizer-body

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_inv_op.Emit (depth - 1);
					s += " ";
					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
					s += " ";
					s += m_finalizer_body.Emit (depth - 1);
				break;
				case production_kind.g_finalizer_declaration_2:
					// emit syntax tree node associated with production
					// finalizer-declaration: attributes-optional extern unsafe-modifier-optional '~' identifier '(' ')' finalizer-body

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_extern.Emit (depth - 1);
					s += " ";
					s += m_unsafe_modifier_optional.Emit (depth - 1);
					s += " ";
					s += m_inv_op.Emit (depth - 1);
					s += " ";
					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
					s += " ";
					s += m_finalizer_body.Emit (depth - 1);
				break;
				case production_kind.g_finalizer_declaration_3:
					// emit syntax tree node associated with production
					// finalizer-declaration: attributes-optional unsafe-modifier extern-optional '~' identifier '(' ')' finalizer-body

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_unsafe_modifier.Emit (depth - 1);
					s += " ";
					s += m_extern_optional.Emit (depth - 1);
					s += " ";
					s += m_inv_op.Emit (depth - 1);
					s += " ";
					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
					s += " ";
					s += m_finalizer_body.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule finalizer-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "finalizer_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_finalizer_declaration_1:
					// emit syntax tree node associated with production
					// finalizer-declaration: attributes-optional '~' identifier '(' ')' finalizer-body

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "inv_op";
					s += ' ';
					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += "lrb";
					s += ' ';
					s += "rrb";
					s += ' ';
					s += m_finalizer_body.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_finalizer_declaration_2:
					// emit syntax tree node associated with production
					// finalizer-declaration: attributes-optional extern unsafe-modifier-optional '~' identifier '(' ')' finalizer-body

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "extern";
					s += ' ';
					s += m_unsafe_modifier_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "inv_op";
					s += ' ';
					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += "lrb";
					s += ' ';
					s += "rrb";
					s += ' ';
					s += m_finalizer_body.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_finalizer_declaration_3:
					// emit syntax tree node associated with production
					// finalizer-declaration: attributes-optional unsafe-modifier extern-optional '~' identifier '(' ')' finalizer-body

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_unsafe_modifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_extern_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "inv_op";
					s += ' ';
					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += "lrb";
					s += ' ';
					s += "rrb";
					s += ' ';
					s += m_finalizer_body.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule finalizer-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule finalizer-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			finalizer_declaration.production_kind kind = (finalizer_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case finalizer_declaration.production_kind.g_finalizer_declaration_1:
					// traverse syntax tree node associated with production
					// finalizer-declaration: attributes-optional '~' identifier '(' ')' finalizer-body

						m_attributes_optional.Visit (visitor, appData);
						m_inv_op.Visit (visitor, appData);
						m_identifier.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
						m_finalizer_body.Visit (visitor, appData);
				break;
				case finalizer_declaration.production_kind.g_finalizer_declaration_2:
					// traverse syntax tree node associated with production
					// finalizer-declaration: attributes-optional extern unsafe-modifier-optional '~' identifier '(' ')' finalizer-body

						m_attributes_optional.Visit (visitor, appData);
						m_extern.Visit (visitor, appData);
						m_unsafe_modifier_optional.Visit (visitor, appData);
						m_inv_op.Visit (visitor, appData);
						m_identifier.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
						m_finalizer_body.Visit (visitor, appData);
				break;
				case finalizer_declaration.production_kind.g_finalizer_declaration_3:
					// traverse syntax tree node associated with production
					// finalizer-declaration: attributes-optional unsafe-modifier extern-optional '~' identifier '(' ')' finalizer-body

						m_attributes_optional.Visit (visitor, appData);
						m_unsafe_modifier.Visit (visitor, appData);
						m_extern_optional.Visit (visitor, appData);
						m_inv_op.Visit (visitor, appData);
						m_identifier.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
						m_finalizer_body.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_attributes_optional?.reparent (this);
			m_inv_op?.reparent (this);
			m_identifier?.reparent (this);
			m_lrb?.reparent (this);
			m_rrb?.reparent (this);
			m_finalizer_body?.reparent (this);
			m_extern?.reparent (this);
			m_unsafe_modifier_optional?.reparent (this);
			m_unsafe_modifier?.reparent (this);
			m_extern_optional?.reparent (this);
		}

		//
		// initialize object associated with syntax rule finalizer-declaration
		//

		public void _init ()
		{
			m_attributes_optional = null;
			m_inv_op = null;
			m_identifier = null;
			m_lrb = null;
			m_rrb = null;
			m_finalizer_body = null;
			m_extern = null;
			m_unsafe_modifier_optional = null;
			m_unsafe_modifier = null;
			m_extern_optional = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule finalizer-declaration

		// counter of all nodes associated with syntax rule finalizer-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule finalizer-declaration
		[DataMember (Name = "m_attributes_optional")] public attributes_optional m_attributes_optional { get; private set; }
		[DataMember (Name = "m_inv_op")] public SyntaxTreeToken m_inv_op { get; private set; }
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		[DataMember (Name = "m_finalizer_body")] public finalizer_body m_finalizer_body { get; private set; }
		[DataMember (Name = "m_extern")] public SyntaxTreeToken m_extern { get; private set; }
		[DataMember (Name = "m_unsafe_modifier_optional")] public unsafe_modifier_optional m_unsafe_modifier_optional { get; private set; }
		[DataMember (Name = "m_unsafe_modifier")] public unsafe_modifier m_unsafe_modifier { get; private set; }
		[DataMember (Name = "m_extern_optional")] public extern_optional m_extern_optional { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule finalizer-declaration

		// delegate function (callback) prototype associated with syntax rule finalizer-declaration
		public delegate bool finalizer_declaration_Callback (SyntaxTreeCallbackReason reason, finalizer_declaration.production_kind kind, finalizer_declaration p_finalizer_declaration);

		// event associated with syntax rule finalizer-declaration
		public event finalizer_declaration_Callback finalizer_declaration_Event;

		// event trigger associated with syntax rule finalizer-declaration
		public bool Raise_finalizer_declaration_Event (SyntaxTreeCallbackReason reason, finalizer_declaration.production_kind kind, finalizer_declaration p_finalizer_declaration)
		{
			bool? status = finalizer_declaration_Event?.Invoke (reason, kind, p_finalizer_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule finalizer-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule finalizer-declaration
		//

		public void Traverse (finalizer_declaration p_finalizer_declaration)
		{
			if (p_finalizer_declaration.isLocked())
				return;
			p_finalizer_declaration.dolock();
			finalizer_declaration.production_kind kind = (finalizer_declaration.production_kind) p_finalizer_declaration.kind;
			p_finalizer_declaration.turn_reset ();
			if (Raise_finalizer_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_finalizer_declaration))
			switch (kind)
			{
				case finalizer_declaration.production_kind.g_finalizer_declaration_1:
					// traverse syntax tree node associated with production
					// finalizer-declaration: attributes-optional '~' identifier '(' ')' finalizer-body

					if (Raise_finalizer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_finalizer_declaration))
						Traverse (p_finalizer_declaration.m_attributes_optional);
					p_finalizer_declaration.turn_inc ();
					if (Raise_finalizer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_finalizer_declaration))
						Traverse (p_finalizer_declaration.m_identifier);
					p_finalizer_declaration.turn_inc ();
					if (Raise_finalizer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_finalizer_declaration))
						Traverse (p_finalizer_declaration.m_finalizer_body);
					p_finalizer_declaration.turn_inc ();
					Raise_finalizer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_finalizer_declaration);
				break;
				case finalizer_declaration.production_kind.g_finalizer_declaration_2:
					// traverse syntax tree node associated with production
					// finalizer-declaration: attributes-optional extern unsafe-modifier-optional '~' identifier '(' ')' finalizer-body

					if (Raise_finalizer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_finalizer_declaration))
						Traverse (p_finalizer_declaration.m_attributes_optional);
					p_finalizer_declaration.turn_inc ();
					if (Raise_finalizer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_finalizer_declaration))
						Traverse (p_finalizer_declaration.m_unsafe_modifier_optional);
					p_finalizer_declaration.turn_inc ();
					if (Raise_finalizer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_finalizer_declaration))
						Traverse (p_finalizer_declaration.m_identifier);
					p_finalizer_declaration.turn_inc ();
					if (Raise_finalizer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_finalizer_declaration))
						Traverse (p_finalizer_declaration.m_finalizer_body);
					p_finalizer_declaration.turn_inc ();
					Raise_finalizer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_finalizer_declaration);
				break;
				case finalizer_declaration.production_kind.g_finalizer_declaration_3:
					// traverse syntax tree node associated with production
					// finalizer-declaration: attributes-optional unsafe-modifier extern-optional '~' identifier '(' ')' finalizer-body

					if (Raise_finalizer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_finalizer_declaration))
						Traverse (p_finalizer_declaration.m_attributes_optional);
					p_finalizer_declaration.turn_inc ();
					if (Raise_finalizer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_finalizer_declaration))
						Traverse (p_finalizer_declaration.m_unsafe_modifier);
					p_finalizer_declaration.turn_inc ();
					if (Raise_finalizer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_finalizer_declaration))
						Traverse (p_finalizer_declaration.m_extern_optional);
					p_finalizer_declaration.turn_inc ();
					if (Raise_finalizer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_finalizer_declaration))
						Traverse (p_finalizer_declaration.m_identifier);
					p_finalizer_declaration.turn_inc ();
					if (Raise_finalizer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_finalizer_declaration))
						Traverse (p_finalizer_declaration.m_finalizer_body);
					p_finalizer_declaration.turn_inc ();
					Raise_finalizer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_finalizer_declaration);
				break;
			}
			Raise_finalizer_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_finalizer_declaration);
			p_finalizer_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule finalizer-declaration
		//

		public void TraverseCommon (finalizer_declaration p_finalizer_declaration)
		{
			finalizer_declaration.production_kind kind = (finalizer_declaration.production_kind) p_finalizer_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_finalizer_declaration))
			switch (kind)
			{
				case finalizer_declaration.production_kind.g_finalizer_declaration_1:
					// traverse syntax tree node associated with production
					// finalizer-declaration: attributes-optional '~' identifier '(' ')' finalizer-body

						TraverseCommon (p_finalizer_declaration.m_attributes_optional);
						TraverseCommon (p_finalizer_declaration.m_inv_op);
						TraverseCommon (p_finalizer_declaration.m_identifier);
						TraverseCommon (p_finalizer_declaration.m_lrb);
						TraverseCommon (p_finalizer_declaration.m_rrb);
						TraverseCommon (p_finalizer_declaration.m_finalizer_body);
				break;
				case finalizer_declaration.production_kind.g_finalizer_declaration_2:
					// traverse syntax tree node associated with production
					// finalizer-declaration: attributes-optional extern unsafe-modifier-optional '~' identifier '(' ')' finalizer-body

						TraverseCommon (p_finalizer_declaration.m_attributes_optional);
						TraverseCommon (p_finalizer_declaration.m_extern);
						TraverseCommon (p_finalizer_declaration.m_unsafe_modifier_optional);
						TraverseCommon (p_finalizer_declaration.m_inv_op);
						TraverseCommon (p_finalizer_declaration.m_identifier);
						TraverseCommon (p_finalizer_declaration.m_lrb);
						TraverseCommon (p_finalizer_declaration.m_rrb);
						TraverseCommon (p_finalizer_declaration.m_finalizer_body);
				break;
				case finalizer_declaration.production_kind.g_finalizer_declaration_3:
					// traverse syntax tree node associated with production
					// finalizer-declaration: attributes-optional unsafe-modifier extern-optional '~' identifier '(' ')' finalizer-body

						TraverseCommon (p_finalizer_declaration.m_attributes_optional);
						TraverseCommon (p_finalizer_declaration.m_unsafe_modifier);
						TraverseCommon (p_finalizer_declaration.m_extern_optional);
						TraverseCommon (p_finalizer_declaration.m_inv_op);
						TraverseCommon (p_finalizer_declaration.m_identifier);
						TraverseCommon (p_finalizer_declaration.m_lrb);
						TraverseCommon (p_finalizer_declaration.m_rrb);
						TraverseCommon (p_finalizer_declaration.m_finalizer_body);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_finalizer_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule finalizer-declaration

		//
		// create syntax tree node associated with production
		// finalizer-declaration: attributes-optional '~' identifier '(' ')' finalizer-body

		//

		public finalizer_declaration finalizer_declaration_1 (attributes_optional p_attributes_optional, SyntaxTreeToken p_token, identifier p_identifier, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2, finalizer_body p_finalizer_body)
		{
			finalizer_declaration p_finalizer_declaration_ref = new finalizer_declaration(p_attributes_optional, p_token, p_identifier, p_token_1, p_token_2, p_finalizer_body);
			p_attributes_optional.parent = p_finalizer_declaration_ref;
			p_token.parent = p_finalizer_declaration_ref;
			p_identifier.parent = p_finalizer_declaration_ref;
			p_token_1.parent = p_finalizer_declaration_ref;
			p_token_2.parent = p_finalizer_declaration_ref;
			p_finalizer_body.parent = p_finalizer_declaration_ref;
			Raise_finalizer_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, finalizer_declaration.production_kind.g_finalizer_declaration_1, p_finalizer_declaration_ref);
			return p_finalizer_declaration_ref;
		}

		//
		// create syntax tree node associated with production
		// finalizer-declaration: attributes-optional extern unsafe-modifier-optional '~' identifier '(' ')' finalizer-body

		//

		public finalizer_declaration finalizer_declaration_2 (attributes_optional p_attributes_optional, SyntaxTreeToken p_token, unsafe_modifier_optional p_unsafe_modifier_optional, SyntaxTreeToken p_token_1, identifier p_identifier, SyntaxTreeToken p_token_2, SyntaxTreeToken p_token_3, finalizer_body p_finalizer_body)
		{
			finalizer_declaration p_finalizer_declaration_ref = new finalizer_declaration(p_attributes_optional, p_token, p_unsafe_modifier_optional, p_token_1, p_identifier, p_token_2, p_token_3, p_finalizer_body);
			p_attributes_optional.parent = p_finalizer_declaration_ref;
			p_token.parent = p_finalizer_declaration_ref;
			p_unsafe_modifier_optional.parent = p_finalizer_declaration_ref;
			p_token_1.parent = p_finalizer_declaration_ref;
			p_identifier.parent = p_finalizer_declaration_ref;
			p_token_2.parent = p_finalizer_declaration_ref;
			p_token_3.parent = p_finalizer_declaration_ref;
			p_finalizer_body.parent = p_finalizer_declaration_ref;
			Raise_finalizer_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, finalizer_declaration.production_kind.g_finalizer_declaration_2, p_finalizer_declaration_ref);
			return p_finalizer_declaration_ref;
		}

		//
		// create syntax tree node associated with production
		// finalizer-declaration: attributes-optional unsafe-modifier extern-optional '~' identifier '(' ')' finalizer-body

		//

		public finalizer_declaration finalizer_declaration_3 (attributes_optional p_attributes_optional, unsafe_modifier p_unsafe_modifier, extern_optional p_extern_optional, SyntaxTreeToken p_token, identifier p_identifier, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2, finalizer_body p_finalizer_body)
		{
			finalizer_declaration p_finalizer_declaration_ref = new finalizer_declaration(p_attributes_optional, p_unsafe_modifier, p_extern_optional, p_token, p_identifier, p_token_1, p_token_2, p_finalizer_body);
			p_attributes_optional.parent = p_finalizer_declaration_ref;
			p_unsafe_modifier.parent = p_finalizer_declaration_ref;
			p_extern_optional.parent = p_finalizer_declaration_ref;
			p_token.parent = p_finalizer_declaration_ref;
			p_identifier.parent = p_finalizer_declaration_ref;
			p_token_1.parent = p_finalizer_declaration_ref;
			p_token_2.parent = p_finalizer_declaration_ref;
			p_finalizer_body.parent = p_finalizer_declaration_ref;
			Raise_finalizer_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, finalizer_declaration.production_kind.g_finalizer_declaration_3, p_finalizer_declaration_ref);
			return p_finalizer_declaration_ref;
		}
		#endregion
	};
}
