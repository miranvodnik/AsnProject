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
	// class associated with syntax rule fixed-size-buffer-declaration
	//

	[DataContract]
	public class	fixed_size_buffer_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule fixed-size-buffer-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule fixed-size-buffer-declaration
		{
			g_fixed_size_buffer_declaration_1 = 1,	// attributes-optional fixed-size-buffer-modifiers-optional fixed buffer-element-type fixed-size-buffer-declarators ';'

		};
		#endregion
		#region production markers associated with the syntax rule fixed-size-buffer-declaration

		// markers associated with production: fixed-size-buffer-declaration -> attributes-optional fixed-size-buffer-modifiers-optional fixed buffer-element-type fixed-size-buffer-declarators ';'

		public enum production_marker_1 : ushort
		{
			m_attributes_optional,
			m_fixed_size_buffer_modifiers_optional,
			m_buffer_element_type,
			m_fixed_size_buffer_declarators,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule fixed-size-buffer-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule fixed-size-buffer-declaration

		//
		// Constructor associated with the following production(s)
		// fixed-size-buffer-declaration -> attributes-optional fixed-size-buffer-modifiers-optional fixed buffer-element-type fixed-size-buffer-declarators ';'

		//

		public fixed_size_buffer_declaration (attributes_optional p_attributes_optional, fixed_size_buffer_modifiers_optional p_fixed_size_buffer_modifiers_optional, SyntaxTreeToken p_token, buffer_element_type p_buffer_element_type, fixed_size_buffer_declarators p_fixed_size_buffer_declarators, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._fixed_size_buffer_declaration_ID, (uint) production_kind.g_fixed_size_buffer_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_fixed_size_buffer_modifiers_optional = p_fixed_size_buffer_modifiers_optional;
			children[2] = m_fixed = p_token;
			children[3] = m_buffer_element_type = p_buffer_element_type;
			children[4] = m_fixed_size_buffer_declarators = p_fixed_size_buffer_declarators;
			children[5] = m_semicolon = p_token_1;
		}

		public fixed_size_buffer_declaration () { }

		// Copy constructor

		public fixed_size_buffer_declaration (fixed_size_buffer_declaration p_fixed_size_buffer_declaration) : base (p_fixed_size_buffer_declaration.id, p_fixed_size_buffer_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_fixed_size_buffer_declaration.appInfo;
			switch ((production_kind) p_fixed_size_buffer_declaration.kind)
			{
				case production_kind.g_fixed_size_buffer_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
					if ((children [0] = m_attributes_optional = (p_fixed_size_buffer_declaration.m_attributes_optional != null) ? new attributes_optional (p_fixed_size_buffer_declaration.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_fixed_size_buffer_modifiers_optional = (p_fixed_size_buffer_declaration.m_fixed_size_buffer_modifiers_optional != null) ? new fixed_size_buffer_modifiers_optional (p_fixed_size_buffer_declaration.m_fixed_size_buffer_modifiers_optional) : null) != null) m_fixed_size_buffer_modifiers_optional.parent = this;
					if ((children [2] = m_fixed = (p_fixed_size_buffer_declaration.m_fixed != null) ? new SyntaxTreeToken (p_fixed_size_buffer_declaration.m_fixed) : null) != null) m_fixed.parent = this;
					if ((children [3] = m_buffer_element_type = (p_fixed_size_buffer_declaration.m_buffer_element_type != null) ? new buffer_element_type (p_fixed_size_buffer_declaration.m_buffer_element_type) : null) != null) m_buffer_element_type.parent = this;
					if ((children [4] = m_fixed_size_buffer_declarators = (p_fixed_size_buffer_declaration.m_fixed_size_buffer_declarators != null) ? new fixed_size_buffer_declarators (p_fixed_size_buffer_declaration.m_fixed_size_buffer_declarators) : null) != null) m_fixed_size_buffer_declarators.parent = this;
					if ((children [5] = m_semicolon = (p_fixed_size_buffer_declaration.m_semicolon != null) ? new SyntaxTreeToken (p_fixed_size_buffer_declaration.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "fixed_size_buffer_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new fixed_size_buffer_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attributes_optional?.Dispose ();
			m_fixed_size_buffer_modifiers_optional?.Dispose ();
			m_fixed?.Dispose ();
			m_buffer_element_type?.Dispose ();
			m_fixed_size_buffer_declarators?.Dispose ();
			m_semicolon?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule fixed-size-buffer-declaration

		// Content changing function(s) associated with production(s) of syntax rule fixed-size-buffer-declaration

		//
		// Content changing function associated with following production(s)
		// fixed-size-buffer-declaration -> attributes-optional fixed-size-buffer-modifiers-optional fixed buffer-element-type fixed-size-buffer-declarators ';'

		//

		public void change(attributes_optional p_attributes_optional, fixed_size_buffer_modifiers_optional p_fixed_size_buffer_modifiers_optional, SyntaxTreeToken p_token, buffer_element_type p_buffer_element_type, fixed_size_buffer_declarators p_fixed_size_buffer_declarators, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_fixed_size_buffer_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_fixed_size_buffer_modifiers_optional = p_fixed_size_buffer_modifiers_optional;
			children [2] = m_fixed = p_token;
			children [3] = m_buffer_element_type = p_buffer_element_type;
			children [4] = m_fixed_size_buffer_declarators = p_fixed_size_buffer_declarators;
			children [5] = m_semicolon = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule fixed-size-buffer-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attributes_optional != null) && m_attributes_optional.checkInclusion (element) ||
				(m_fixed_size_buffer_modifiers_optional != null) && m_fixed_size_buffer_modifiers_optional.checkInclusion (element) ||
				(m_fixed != null) && m_fixed.checkInclusion (element) ||
				(m_buffer_element_type != null) && m_buffer_element_type.checkInclusion (element) ||
				(m_fixed_size_buffer_declarators != null) && m_fixed_size_buffer_declarators.checkInclusion (element) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule fixed-size-buffer-declaration

		//
		// emit production tree node associated with any production of syntax rule fixed-size-buffer-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_fixed_size_buffer_declaration_1:
					// emit syntax tree node associated with production
					// fixed-size-buffer-declaration: attributes-optional fixed-size-buffer-modifiers-optional fixed buffer-element-type fixed-size-buffer-declarators ';'

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_fixed_size_buffer_modifiers_optional.Emit (depth - 1);
					s += " ";
					s += m_fixed.Emit (depth - 1);
					s += " ";
					s += m_buffer_element_type.Emit (depth - 1);
					s += " ";
					s += m_fixed_size_buffer_declarators.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule fixed-size-buffer-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "fixed_size_buffer_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_fixed_size_buffer_declaration_1:
					// emit syntax tree node associated with production
					// fixed-size-buffer-declaration: attributes-optional fixed-size-buffer-modifiers-optional fixed buffer-element-type fixed-size-buffer-declarators ';'

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_fixed_size_buffer_modifiers_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "fixed";
					s += ' ';
					s += m_buffer_element_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_fixed_size_buffer_declarators.EmitProductionTree (depth - 1);
					s += ' ';
					s += "semicolon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule fixed-size-buffer-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule fixed-size-buffer-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			fixed_size_buffer_declaration.production_kind kind = (fixed_size_buffer_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case fixed_size_buffer_declaration.production_kind.g_fixed_size_buffer_declaration_1:
					// traverse syntax tree node associated with production
					// fixed-size-buffer-declaration: attributes-optional fixed-size-buffer-modifiers-optional fixed buffer-element-type fixed-size-buffer-declarators ';'

						m_attributes_optional.Visit (visitor, appData);
						m_fixed_size_buffer_modifiers_optional.Visit (visitor, appData);
						m_fixed.Visit (visitor, appData);
						m_buffer_element_type.Visit (visitor, appData);
						m_fixed_size_buffer_declarators.Visit (visitor, appData);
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
			m_fixed_size_buffer_modifiers_optional?.reparent (this);
			m_fixed?.reparent (this);
			m_buffer_element_type?.reparent (this);
			m_fixed_size_buffer_declarators?.reparent (this);
			m_semicolon?.reparent (this);
		}

		//
		// initialize object associated with syntax rule fixed-size-buffer-declaration
		//

		public void _init ()
		{
			m_attributes_optional = null;
			m_fixed_size_buffer_modifiers_optional = null;
			m_fixed = null;
			m_buffer_element_type = null;
			m_fixed_size_buffer_declarators = null;
			m_semicolon = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule fixed-size-buffer-declaration

		// counter of all nodes associated with syntax rule fixed-size-buffer-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule fixed-size-buffer-declaration
		[DataMember (Name = "m_attributes_optional")] public attributes_optional m_attributes_optional { get; private set; }
		[DataMember (Name = "m_fixed_size_buffer_modifiers_optional")] public fixed_size_buffer_modifiers_optional m_fixed_size_buffer_modifiers_optional { get; private set; }
		[DataMember (Name = "m_fixed")] public SyntaxTreeToken m_fixed { get; private set; }
		[DataMember (Name = "m_buffer_element_type")] public buffer_element_type m_buffer_element_type { get; private set; }
		[DataMember (Name = "m_fixed_size_buffer_declarators")] public fixed_size_buffer_declarators m_fixed_size_buffer_declarators { get; private set; }
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule fixed-size-buffer-declaration

		// delegate function (callback) prototype associated with syntax rule fixed-size-buffer-declaration
		public delegate bool fixed_size_buffer_declaration_Callback (SyntaxTreeCallbackReason reason, fixed_size_buffer_declaration.production_kind kind, fixed_size_buffer_declaration p_fixed_size_buffer_declaration);

		// event associated with syntax rule fixed-size-buffer-declaration
		public event fixed_size_buffer_declaration_Callback fixed_size_buffer_declaration_Event;

		// event trigger associated with syntax rule fixed-size-buffer-declaration
		public bool Raise_fixed_size_buffer_declaration_Event (SyntaxTreeCallbackReason reason, fixed_size_buffer_declaration.production_kind kind, fixed_size_buffer_declaration p_fixed_size_buffer_declaration)
		{
			bool? status = fixed_size_buffer_declaration_Event?.Invoke (reason, kind, p_fixed_size_buffer_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule fixed-size-buffer-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule fixed-size-buffer-declaration
		//

		public void Traverse (fixed_size_buffer_declaration p_fixed_size_buffer_declaration)
		{
			if (p_fixed_size_buffer_declaration.isLocked())
				return;
			p_fixed_size_buffer_declaration.dolock();
			fixed_size_buffer_declaration.production_kind kind = (fixed_size_buffer_declaration.production_kind) p_fixed_size_buffer_declaration.kind;
			p_fixed_size_buffer_declaration.turn_reset ();
			if (Raise_fixed_size_buffer_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_fixed_size_buffer_declaration))
			switch (kind)
			{
				case fixed_size_buffer_declaration.production_kind.g_fixed_size_buffer_declaration_1:
					// traverse syntax tree node associated with production
					// fixed-size-buffer-declaration: attributes-optional fixed-size-buffer-modifiers-optional fixed buffer-element-type fixed-size-buffer-declarators ';'

					if (Raise_fixed_size_buffer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_fixed_size_buffer_declaration))
						Traverse (p_fixed_size_buffer_declaration.m_attributes_optional);
					p_fixed_size_buffer_declaration.turn_inc ();
					if (Raise_fixed_size_buffer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_fixed_size_buffer_declaration))
						Traverse (p_fixed_size_buffer_declaration.m_fixed_size_buffer_modifiers_optional);
					p_fixed_size_buffer_declaration.turn_inc ();
					if (Raise_fixed_size_buffer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_fixed_size_buffer_declaration))
						Traverse (p_fixed_size_buffer_declaration.m_buffer_element_type);
					p_fixed_size_buffer_declaration.turn_inc ();
					if (Raise_fixed_size_buffer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_fixed_size_buffer_declaration))
						Traverse (p_fixed_size_buffer_declaration.m_fixed_size_buffer_declarators);
					p_fixed_size_buffer_declaration.turn_inc ();
					Raise_fixed_size_buffer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_fixed_size_buffer_declaration);
				break;
			}
			Raise_fixed_size_buffer_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_fixed_size_buffer_declaration);
			p_fixed_size_buffer_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule fixed-size-buffer-declaration
		//

		public void TraverseCommon (fixed_size_buffer_declaration p_fixed_size_buffer_declaration)
		{
			fixed_size_buffer_declaration.production_kind kind = (fixed_size_buffer_declaration.production_kind) p_fixed_size_buffer_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_fixed_size_buffer_declaration))
			switch (kind)
			{
				case fixed_size_buffer_declaration.production_kind.g_fixed_size_buffer_declaration_1:
					// traverse syntax tree node associated with production
					// fixed-size-buffer-declaration: attributes-optional fixed-size-buffer-modifiers-optional fixed buffer-element-type fixed-size-buffer-declarators ';'

						TraverseCommon (p_fixed_size_buffer_declaration.m_attributes_optional);
						TraverseCommon (p_fixed_size_buffer_declaration.m_fixed_size_buffer_modifiers_optional);
						TraverseCommon (p_fixed_size_buffer_declaration.m_fixed);
						TraverseCommon (p_fixed_size_buffer_declaration.m_buffer_element_type);
						TraverseCommon (p_fixed_size_buffer_declaration.m_fixed_size_buffer_declarators);
						TraverseCommon (p_fixed_size_buffer_declaration.m_semicolon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_fixed_size_buffer_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule fixed-size-buffer-declaration

		//
		// create syntax tree node associated with production
		// fixed-size-buffer-declaration: attributes-optional fixed-size-buffer-modifiers-optional fixed buffer-element-type fixed-size-buffer-declarators ';'

		//

		public fixed_size_buffer_declaration fixed_size_buffer_declaration_1 (attributes_optional p_attributes_optional, fixed_size_buffer_modifiers_optional p_fixed_size_buffer_modifiers_optional, SyntaxTreeToken p_token, buffer_element_type p_buffer_element_type, fixed_size_buffer_declarators p_fixed_size_buffer_declarators, SyntaxTreeToken p_token_1)
		{
			fixed_size_buffer_declaration p_fixed_size_buffer_declaration_ref = new fixed_size_buffer_declaration(p_attributes_optional, p_fixed_size_buffer_modifiers_optional, p_token, p_buffer_element_type, p_fixed_size_buffer_declarators, p_token_1);
			p_attributes_optional.parent = p_fixed_size_buffer_declaration_ref;
			p_fixed_size_buffer_modifiers_optional.parent = p_fixed_size_buffer_declaration_ref;
			p_token.parent = p_fixed_size_buffer_declaration_ref;
			p_buffer_element_type.parent = p_fixed_size_buffer_declaration_ref;
			p_fixed_size_buffer_declarators.parent = p_fixed_size_buffer_declaration_ref;
			p_token_1.parent = p_fixed_size_buffer_declaration_ref;
			Raise_fixed_size_buffer_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, fixed_size_buffer_declaration.production_kind.g_fixed_size_buffer_declaration_1, p_fixed_size_buffer_declaration_ref);
			return p_fixed_size_buffer_declaration_ref;
		}
		#endregion
	};
}
