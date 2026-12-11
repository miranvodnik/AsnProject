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
	// class associated with syntax rule local-variable-declaration
	//

	[DataContract]
	public class	local_variable_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule local-variable-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule local-variable-declaration
		{
			g_local_variable_declaration_1 = 1,	// ref-readonly-optional local-variable-type local-variable-declarators

		};
		#endregion
		#region production markers associated with the syntax rule local-variable-declaration

		// markers associated with production: local-variable-declaration -> ref-readonly-optional local-variable-type local-variable-declarators

		public enum production_marker_1 : ushort
		{
			m_ref_readonly_optional,
			m_local_variable_type,
			m_local_variable_declarators,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule local-variable-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule local-variable-declaration

		//
		// Constructor associated with the following production(s)
		// local-variable-declaration -> ref-readonly-optional local-variable-type local-variable-declarators

		//

		public local_variable_declaration (ref_readonly_optional p_ref_readonly_optional, local_variable_type p_local_variable_type, local_variable_declarators p_local_variable_declarators) : base ((uint) ProductionID._local_variable_declaration_ID, (uint) production_kind.g_local_variable_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_ref_readonly_optional = p_ref_readonly_optional;
			children[1] = m_local_variable_type = p_local_variable_type;
			children[2] = m_local_variable_declarators = p_local_variable_declarators;
		}

		public local_variable_declaration () { }

		// Copy constructor

		public local_variable_declaration (local_variable_declaration p_local_variable_declaration) : base (p_local_variable_declaration.id, p_local_variable_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_local_variable_declaration.appInfo;
			switch ((production_kind) p_local_variable_declaration.kind)
			{
				case production_kind.g_local_variable_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_ref_readonly_optional = (p_local_variable_declaration.m_ref_readonly_optional != null) ? new ref_readonly_optional (p_local_variable_declaration.m_ref_readonly_optional) : null) != null) m_ref_readonly_optional.parent = this;
					if ((children [1] = m_local_variable_type = (p_local_variable_declaration.m_local_variable_type != null) ? new local_variable_type (p_local_variable_declaration.m_local_variable_type) : null) != null) m_local_variable_type.parent = this;
					if ((children [2] = m_local_variable_declarators = (p_local_variable_declaration.m_local_variable_declarators != null) ? new local_variable_declarators (p_local_variable_declaration.m_local_variable_declarators) : null) != null) m_local_variable_declarators.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "local_variable_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new local_variable_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_ref_readonly_optional?.Dispose ();
			m_local_variable_type?.Dispose ();
			m_local_variable_declarators?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule local-variable-declaration

		// Content changing function(s) associated with production(s) of syntax rule local-variable-declaration

		//
		// Content changing function associated with following production(s)
		// local-variable-declaration -> ref-readonly-optional local-variable-type local-variable-declarators

		//

		public void change(ref_readonly_optional p_ref_readonly_optional, local_variable_type p_local_variable_type, local_variable_declarators p_local_variable_declarators)
		{
			_init ();
			this.kind = (uint) production_kind.g_local_variable_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_ref_readonly_optional = p_ref_readonly_optional;
			children [1] = m_local_variable_type = p_local_variable_type;
			children [2] = m_local_variable_declarators = p_local_variable_declarators;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule local-variable-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_ref_readonly_optional != null) && m_ref_readonly_optional.checkInclusion (element) ||
				(m_local_variable_type != null) && m_local_variable_type.checkInclusion (element) ||
				(m_local_variable_declarators != null) && m_local_variable_declarators.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule local-variable-declaration

		//
		// emit production tree node associated with any production of syntax rule local-variable-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_local_variable_declaration_1:
					// emit syntax tree node associated with production
					// local-variable-declaration: ref-readonly-optional local-variable-type local-variable-declarators

					s += m_ref_readonly_optional.Emit (depth - 1);
					s += " ";
					s += m_local_variable_type.Emit (depth - 1);
					s += " ";
					s += m_local_variable_declarators.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule local-variable-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "local_variable_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_local_variable_declaration_1:
					// emit syntax tree node associated with production
					// local-variable-declaration: ref-readonly-optional local-variable-type local-variable-declarators

					s += m_ref_readonly_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_local_variable_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_local_variable_declarators.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule local-variable-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule local-variable-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			local_variable_declaration.production_kind kind = (local_variable_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case local_variable_declaration.production_kind.g_local_variable_declaration_1:
					// traverse syntax tree node associated with production
					// local-variable-declaration: ref-readonly-optional local-variable-type local-variable-declarators

						m_ref_readonly_optional.Visit (visitor, appData);
						m_local_variable_type.Visit (visitor, appData);
						m_local_variable_declarators.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_ref_readonly_optional?.reparent (this);
			m_local_variable_type?.reparent (this);
			m_local_variable_declarators?.reparent (this);
		}

		//
		// initialize object associated with syntax rule local-variable-declaration
		//

		public void _init ()
		{
			m_ref_readonly_optional = null;
			m_local_variable_type = null;
			m_local_variable_declarators = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule local-variable-declaration

		// counter of all nodes associated with syntax rule local-variable-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule local-variable-declaration
		[DataMember (Name = "m_ref_readonly_optional")] public ref_readonly_optional m_ref_readonly_optional { get; private set; }
		[DataMember (Name = "m_local_variable_type")] public local_variable_type m_local_variable_type { get; private set; }
		[DataMember (Name = "m_local_variable_declarators")] public local_variable_declarators m_local_variable_declarators { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule local-variable-declaration

		// delegate function (callback) prototype associated with syntax rule local-variable-declaration
		public delegate bool local_variable_declaration_Callback (SyntaxTreeCallbackReason reason, local_variable_declaration.production_kind kind, local_variable_declaration p_local_variable_declaration);

		// event associated with syntax rule local-variable-declaration
		public event local_variable_declaration_Callback local_variable_declaration_Event;

		// event trigger associated with syntax rule local-variable-declaration
		public bool Raise_local_variable_declaration_Event (SyntaxTreeCallbackReason reason, local_variable_declaration.production_kind kind, local_variable_declaration p_local_variable_declaration)
		{
			bool? status = local_variable_declaration_Event?.Invoke (reason, kind, p_local_variable_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule local-variable-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule local-variable-declaration
		//

		public void Traverse (local_variable_declaration p_local_variable_declaration)
		{
			if (p_local_variable_declaration.isLocked())
				return;
			p_local_variable_declaration.dolock();
			local_variable_declaration.production_kind kind = (local_variable_declaration.production_kind) p_local_variable_declaration.kind;
			p_local_variable_declaration.turn_reset ();
			if (Raise_local_variable_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_local_variable_declaration))
			switch (kind)
			{
				case local_variable_declaration.production_kind.g_local_variable_declaration_1:
					// traverse syntax tree node associated with production
					// local-variable-declaration: ref-readonly-optional local-variable-type local-variable-declarators

					if (Raise_local_variable_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_local_variable_declaration))
						Traverse (p_local_variable_declaration.m_ref_readonly_optional);
					p_local_variable_declaration.turn_inc ();
					if (Raise_local_variable_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_local_variable_declaration))
						Traverse (p_local_variable_declaration.m_local_variable_type);
					p_local_variable_declaration.turn_inc ();
					if (Raise_local_variable_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_local_variable_declaration))
						Traverse (p_local_variable_declaration.m_local_variable_declarators);
					p_local_variable_declaration.turn_inc ();
					Raise_local_variable_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_local_variable_declaration);
				break;
			}
			Raise_local_variable_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_local_variable_declaration);
			p_local_variable_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule local-variable-declaration
		//

		public void TraverseCommon (local_variable_declaration p_local_variable_declaration)
		{
			local_variable_declaration.production_kind kind = (local_variable_declaration.production_kind) p_local_variable_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_local_variable_declaration))
			switch (kind)
			{
				case local_variable_declaration.production_kind.g_local_variable_declaration_1:
					// traverse syntax tree node associated with production
					// local-variable-declaration: ref-readonly-optional local-variable-type local-variable-declarators

						TraverseCommon (p_local_variable_declaration.m_ref_readonly_optional);
						TraverseCommon (p_local_variable_declaration.m_local_variable_type);
						TraverseCommon (p_local_variable_declaration.m_local_variable_declarators);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_local_variable_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule local-variable-declaration

		//
		// create syntax tree node associated with production
		// local-variable-declaration: ref-readonly-optional local-variable-type local-variable-declarators

		//

		public local_variable_declaration local_variable_declaration_1 (ref_readonly_optional p_ref_readonly_optional, local_variable_type p_local_variable_type, local_variable_declarators p_local_variable_declarators)
		{
			local_variable_declaration p_local_variable_declaration_ref = new local_variable_declaration(p_ref_readonly_optional, p_local_variable_type, p_local_variable_declarators);
			p_ref_readonly_optional.parent = p_local_variable_declaration_ref;
			p_local_variable_type.parent = p_local_variable_declaration_ref;
			p_local_variable_declarators.parent = p_local_variable_declaration_ref;
			Raise_local_variable_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, local_variable_declaration.production_kind.g_local_variable_declaration_1, p_local_variable_declaration_ref);
			return p_local_variable_declaration_ref;
		}
		#endregion
	};
}
