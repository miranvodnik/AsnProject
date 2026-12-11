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
	// class associated with syntax rule constant-declaration
	//

	[DataContract]
	public class	constant_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule constant-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule constant-declaration
		{
			g_constant_declaration_1 = 1,	// attributes-optional constant-modifiers-optional const type constant-declarators ';'

		};
		#endregion
		#region production markers associated with the syntax rule constant-declaration

		// markers associated with production: constant-declaration -> attributes-optional constant-modifiers-optional const type constant-declarators ';'

		public enum production_marker_1 : ushort
		{
			m_attributes_optional,
			m_constant_modifiers_optional,
			m_type,
			m_constant_declarators,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule constant-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule constant-declaration

		//
		// Constructor associated with the following production(s)
		// constant-declaration -> attributes-optional constant-modifiers-optional const type constant-declarators ';'

		//

		public constant_declaration (attributes_optional p_attributes_optional, constant_modifiers_optional p_constant_modifiers_optional, SyntaxTreeToken p_token, type p_type, constant_declarators p_constant_declarators, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._constant_declaration_ID, (uint) production_kind.g_constant_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_constant_modifiers_optional = p_constant_modifiers_optional;
			children[2] = m_const = p_token;
			children[3] = m_type = p_type;
			children[4] = m_constant_declarators = p_constant_declarators;
			children[5] = m_semicolon = p_token_1;
		}

		public constant_declaration () { }

		// Copy constructor

		public constant_declaration (constant_declaration p_constant_declaration) : base (p_constant_declaration.id, p_constant_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_constant_declaration.appInfo;
			switch ((production_kind) p_constant_declaration.kind)
			{
				case production_kind.g_constant_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
					if ((children [0] = m_attributes_optional = (p_constant_declaration.m_attributes_optional != null) ? new attributes_optional (p_constant_declaration.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_constant_modifiers_optional = (p_constant_declaration.m_constant_modifiers_optional != null) ? new constant_modifiers_optional (p_constant_declaration.m_constant_modifiers_optional) : null) != null) m_constant_modifiers_optional.parent = this;
					if ((children [2] = m_const = (p_constant_declaration.m_const != null) ? new SyntaxTreeToken (p_constant_declaration.m_const) : null) != null) m_const.parent = this;
					if ((children [3] = m_type = (p_constant_declaration.m_type != null) ? new type (p_constant_declaration.m_type) : null) != null) m_type.parent = this;
					if ((children [4] = m_constant_declarators = (p_constant_declaration.m_constant_declarators != null) ? new constant_declarators (p_constant_declaration.m_constant_declarators) : null) != null) m_constant_declarators.parent = this;
					if ((children [5] = m_semicolon = (p_constant_declaration.m_semicolon != null) ? new SyntaxTreeToken (p_constant_declaration.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "constant_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new constant_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attributes_optional?.Dispose ();
			m_constant_modifiers_optional?.Dispose ();
			m_const?.Dispose ();
			m_type?.Dispose ();
			m_constant_declarators?.Dispose ();
			m_semicolon?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule constant-declaration

		// Content changing function(s) associated with production(s) of syntax rule constant-declaration

		//
		// Content changing function associated with following production(s)
		// constant-declaration -> attributes-optional constant-modifiers-optional const type constant-declarators ';'

		//

		public void change(attributes_optional p_attributes_optional, constant_modifiers_optional p_constant_modifiers_optional, SyntaxTreeToken p_token, type p_type, constant_declarators p_constant_declarators, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_constant_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_constant_modifiers_optional = p_constant_modifiers_optional;
			children [2] = m_const = p_token;
			children [3] = m_type = p_type;
			children [4] = m_constant_declarators = p_constant_declarators;
			children [5] = m_semicolon = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule constant-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attributes_optional != null) && m_attributes_optional.checkInclusion (element) ||
				(m_constant_modifiers_optional != null) && m_constant_modifiers_optional.checkInclusion (element) ||
				(m_const != null) && m_const.checkInclusion (element) ||
				(m_type != null) && m_type.checkInclusion (element) ||
				(m_constant_declarators != null) && m_constant_declarators.checkInclusion (element) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule constant-declaration

		//
		// emit production tree node associated with any production of syntax rule constant-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_constant_declaration_1:
					// emit syntax tree node associated with production
					// constant-declaration: attributes-optional constant-modifiers-optional const type constant-declarators ';'

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_constant_modifiers_optional.Emit (depth - 1);
					s += " ";
					s += m_const.Emit (depth - 1);
					s += " ";
					s += m_type.Emit (depth - 1);
					s += " ";
					s += m_constant_declarators.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule constant-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "constant_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_constant_declaration_1:
					// emit syntax tree node associated with production
					// constant-declaration: attributes-optional constant-modifiers-optional const type constant-declarators ';'

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_constant_modifiers_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "const";
					s += ' ';
					s += m_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_constant_declarators.EmitProductionTree (depth - 1);
					s += ' ';
					s += "semicolon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule constant-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule constant-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			constant_declaration.production_kind kind = (constant_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case constant_declaration.production_kind.g_constant_declaration_1:
					// traverse syntax tree node associated with production
					// constant-declaration: attributes-optional constant-modifiers-optional const type constant-declarators ';'

						m_attributes_optional.Visit (visitor, appData);
						m_constant_modifiers_optional.Visit (visitor, appData);
						m_const.Visit (visitor, appData);
						m_type.Visit (visitor, appData);
						m_constant_declarators.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_attributes_optional?.reparent (this);
			m_constant_modifiers_optional?.reparent (this);
			m_const?.reparent (this);
			m_type?.reparent (this);
			m_constant_declarators?.reparent (this);
			m_semicolon?.reparent (this);
		}

		//
		// initialize object associated with syntax rule constant-declaration
		//

		public void _init ()
		{
			m_attributes_optional = null;
			m_constant_modifiers_optional = null;
			m_const = null;
			m_type = null;
			m_constant_declarators = null;
			m_semicolon = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule constant-declaration

		// counter of all nodes associated with syntax rule constant-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule constant-declaration
		[DataMember (Name = "m_attributes_optional")] public attributes_optional m_attributes_optional { get; private set; }
		[DataMember (Name = "m_constant_modifiers_optional")] public constant_modifiers_optional m_constant_modifiers_optional { get; private set; }
		[DataMember (Name = "m_const")] public SyntaxTreeToken m_const { get; private set; }
		[DataMember (Name = "m_type")] public type m_type { get; private set; }
		[DataMember (Name = "m_constant_declarators")] public constant_declarators m_constant_declarators { get; private set; }
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule constant-declaration

		// delegate function (callback) prototype associated with syntax rule constant-declaration
		public delegate bool constant_declaration_Callback (SyntaxTreeCallbackReason reason, constant_declaration.production_kind kind, constant_declaration p_constant_declaration);

		// event associated with syntax rule constant-declaration
		public event constant_declaration_Callback constant_declaration_Event;

		// event trigger associated with syntax rule constant-declaration
		public bool Raise_constant_declaration_Event (SyntaxTreeCallbackReason reason, constant_declaration.production_kind kind, constant_declaration p_constant_declaration)
		{
			bool? status = constant_declaration_Event?.Invoke (reason, kind, p_constant_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule constant-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule constant-declaration
		//

		public void Traverse (constant_declaration p_constant_declaration)
		{
			if (p_constant_declaration.isLocked())
				return;
			p_constant_declaration.dolock();
			constant_declaration.production_kind kind = (constant_declaration.production_kind) p_constant_declaration.kind;
			p_constant_declaration.turn_reset ();
			if (Raise_constant_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_constant_declaration))
			switch (kind)
			{
				case constant_declaration.production_kind.g_constant_declaration_1:
					// traverse syntax tree node associated with production
					// constant-declaration: attributes-optional constant-modifiers-optional const type constant-declarators ';'

					if (Raise_constant_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constant_declaration))
						Traverse (p_constant_declaration.m_attributes_optional);
					p_constant_declaration.turn_inc ();
					if (Raise_constant_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constant_declaration))
						Traverse (p_constant_declaration.m_constant_modifiers_optional);
					p_constant_declaration.turn_inc ();
					if (Raise_constant_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constant_declaration))
						Traverse (p_constant_declaration.m_type);
					p_constant_declaration.turn_inc ();
					if (Raise_constant_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constant_declaration))
						Traverse (p_constant_declaration.m_constant_declarators);
					p_constant_declaration.turn_inc ();
					Raise_constant_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constant_declaration);
				break;
			}
			Raise_constant_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_constant_declaration);
			p_constant_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule constant-declaration
		//

		public void TraverseCommon (constant_declaration p_constant_declaration)
		{
			constant_declaration.production_kind kind = (constant_declaration.production_kind) p_constant_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_constant_declaration))
			switch (kind)
			{
				case constant_declaration.production_kind.g_constant_declaration_1:
					// traverse syntax tree node associated with production
					// constant-declaration: attributes-optional constant-modifiers-optional const type constant-declarators ';'

						TraverseCommon (p_constant_declaration.m_attributes_optional);
						TraverseCommon (p_constant_declaration.m_constant_modifiers_optional);
						TraverseCommon (p_constant_declaration.m_const);
						TraverseCommon (p_constant_declaration.m_type);
						TraverseCommon (p_constant_declaration.m_constant_declarators);
						TraverseCommon (p_constant_declaration.m_semicolon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_constant_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule constant-declaration

		//
		// create syntax tree node associated with production
		// constant-declaration: attributes-optional constant-modifiers-optional const type constant-declarators ';'

		//

		public constant_declaration constant_declaration_1 (attributes_optional p_attributes_optional, constant_modifiers_optional p_constant_modifiers_optional, SyntaxTreeToken p_token, type p_type, constant_declarators p_constant_declarators, SyntaxTreeToken p_token_1)
		{
			constant_declaration p_constant_declaration_ref = new constant_declaration(p_attributes_optional, p_constant_modifiers_optional, p_token, p_type, p_constant_declarators, p_token_1);
			p_attributes_optional.parent = p_constant_declaration_ref;
			p_constant_modifiers_optional.parent = p_constant_declaration_ref;
			p_token.parent = p_constant_declaration_ref;
			p_type.parent = p_constant_declaration_ref;
			p_constant_declarators.parent = p_constant_declaration_ref;
			p_token_1.parent = p_constant_declaration_ref;
			Raise_constant_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, constant_declaration.production_kind.g_constant_declaration_1, p_constant_declaration_ref);
			return p_constant_declaration_ref;
		}
		#endregion
	};
}
