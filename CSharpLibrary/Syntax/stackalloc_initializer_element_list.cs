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
	// class associated with syntax rule stackalloc-initializer-element-list
	//

	[DataContract]
	public class	stackalloc_initializer_element_list : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule stackalloc-initializer-element-list
		public enum production_kind : ushort	// enumerated production(s) of syntax rule stackalloc-initializer-element-list
		{
			g_stackalloc_initializer_element_list_1 = 1,	// stackalloc-element-initializer-set coma-sign-optional

		};
		#endregion
		#region production markers associated with the syntax rule stackalloc-initializer-element-list

		// markers associated with production: stackalloc-initializer-element-list -> stackalloc-element-initializer-set coma-sign-optional

		public enum production_marker_1 : ushort
		{
			m_stackalloc_element_initializer_set,
			m_coma_sign_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule stackalloc-initializer-element-list

		// Constructor declaration(s) associated with production(s) of syntax rule stackalloc-initializer-element-list

		//
		// Constructor associated with the following production(s)
		// stackalloc-initializer-element-list -> stackalloc-element-initializer-set coma-sign-optional

		//

		public stackalloc_initializer_element_list (stackalloc_element_initializer_set p_stackalloc_element_initializer_set, coma_sign_optional p_coma_sign_optional) : base ((uint) ProductionID._stackalloc_initializer_element_list_ID, (uint) production_kind.g_stackalloc_initializer_element_list_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_stackalloc_element_initializer_set = p_stackalloc_element_initializer_set;
			children[1] = m_coma_sign_optional = p_coma_sign_optional;
		}

		public stackalloc_initializer_element_list () { }

		// Copy constructor

		public stackalloc_initializer_element_list (stackalloc_initializer_element_list p_stackalloc_initializer_element_list) : base (p_stackalloc_initializer_element_list.id, p_stackalloc_initializer_element_list.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_stackalloc_initializer_element_list.appInfo;
			switch ((production_kind) p_stackalloc_initializer_element_list.kind)
			{
				case production_kind.g_stackalloc_initializer_element_list_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_stackalloc_element_initializer_set = (p_stackalloc_initializer_element_list.m_stackalloc_element_initializer_set != null) ? new stackalloc_element_initializer_set (p_stackalloc_initializer_element_list.m_stackalloc_element_initializer_set) : null) != null) m_stackalloc_element_initializer_set.parent = this;
					if ((children [1] = m_coma_sign_optional = (p_stackalloc_initializer_element_list.m_coma_sign_optional != null) ? new coma_sign_optional (p_stackalloc_initializer_element_list.m_coma_sign_optional) : null) != null) m_coma_sign_optional.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "stackalloc_initializer_element_list" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new stackalloc_initializer_element_list (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_stackalloc_element_initializer_set?.Dispose ();
			m_coma_sign_optional?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule stackalloc-initializer-element-list

		// Content changing function(s) associated with production(s) of syntax rule stackalloc-initializer-element-list

		//
		// Content changing function associated with following production(s)
		// stackalloc-initializer-element-list -> stackalloc-element-initializer-set coma-sign-optional

		//

		public void change(stackalloc_element_initializer_set p_stackalloc_element_initializer_set, coma_sign_optional p_coma_sign_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_stackalloc_initializer_element_list_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_stackalloc_element_initializer_set = p_stackalloc_element_initializer_set;
			children [1] = m_coma_sign_optional = p_coma_sign_optional;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule stackalloc-initializer-element-list
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_stackalloc_element_initializer_set != null) && m_stackalloc_element_initializer_set.checkInclusion (element) ||
				(m_coma_sign_optional != null) && m_coma_sign_optional.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule stackalloc-initializer-element-list

		//
		// emit production tree node associated with any production of syntax rule stackalloc-initializer-element-list
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_stackalloc_initializer_element_list_1:
					// emit syntax tree node associated with production
					// stackalloc-initializer-element-list: stackalloc-element-initializer-set coma-sign-optional

					s += m_stackalloc_element_initializer_set.Emit (depth - 1);
					s += " ";
					s += m_coma_sign_optional.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule stackalloc-initializer-element-list
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "stackalloc_initializer_element_list (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_stackalloc_initializer_element_list_1:
					// emit syntax tree node associated with production
					// stackalloc-initializer-element-list: stackalloc-element-initializer-set coma-sign-optional

					s += m_stackalloc_element_initializer_set.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_coma_sign_optional.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule stackalloc-initializer-element-list

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule stackalloc-initializer-element-list with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			stackalloc_initializer_element_list.production_kind kind = (stackalloc_initializer_element_list.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case stackalloc_initializer_element_list.production_kind.g_stackalloc_initializer_element_list_1:
					// traverse syntax tree node associated with production
					// stackalloc-initializer-element-list: stackalloc-element-initializer-set coma-sign-optional

						m_stackalloc_element_initializer_set.Visit (visitor, appData);
						m_coma_sign_optional.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_stackalloc_element_initializer_set?.reparent (this);
			m_coma_sign_optional?.reparent (this);
		}

		//
		// initialize object associated with syntax rule stackalloc-initializer-element-list
		//

		public void _init ()
		{
			m_stackalloc_element_initializer_set = null;
			m_coma_sign_optional = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule stackalloc-initializer-element-list

		// counter of all nodes associated with syntax rule stackalloc-initializer-element-list
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule stackalloc-initializer-element-list
		[DataMember (Name = "m_stackalloc_element_initializer_set")] public stackalloc_element_initializer_set m_stackalloc_element_initializer_set { get; private set; }
		[DataMember (Name = "m_coma_sign_optional")] public coma_sign_optional m_coma_sign_optional { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule stackalloc-initializer-element-list

		// delegate function (callback) prototype associated with syntax rule stackalloc-initializer-element-list
		public delegate bool stackalloc_initializer_element_list_Callback (SyntaxTreeCallbackReason reason, stackalloc_initializer_element_list.production_kind kind, stackalloc_initializer_element_list p_stackalloc_initializer_element_list);

		// event associated with syntax rule stackalloc-initializer-element-list
		public event stackalloc_initializer_element_list_Callback stackalloc_initializer_element_list_Event;

		// event trigger associated with syntax rule stackalloc-initializer-element-list
		public bool Raise_stackalloc_initializer_element_list_Event (SyntaxTreeCallbackReason reason, stackalloc_initializer_element_list.production_kind kind, stackalloc_initializer_element_list p_stackalloc_initializer_element_list)
		{
			bool? status = stackalloc_initializer_element_list_Event?.Invoke (reason, kind, p_stackalloc_initializer_element_list);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule stackalloc-initializer-element-list
		//
		// traverse syntax tree node associated with any production of syntax rule stackalloc-initializer-element-list
		//

		public void Traverse (stackalloc_initializer_element_list p_stackalloc_initializer_element_list)
		{
			if (p_stackalloc_initializer_element_list.isLocked())
				return;
			p_stackalloc_initializer_element_list.dolock();
			stackalloc_initializer_element_list.production_kind kind = (stackalloc_initializer_element_list.production_kind) p_stackalloc_initializer_element_list.kind;
			p_stackalloc_initializer_element_list.turn_reset ();
			if (Raise_stackalloc_initializer_element_list_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_stackalloc_initializer_element_list))
			switch (kind)
			{
				case stackalloc_initializer_element_list.production_kind.g_stackalloc_initializer_element_list_1:
					// traverse syntax tree node associated with production
					// stackalloc-initializer-element-list: stackalloc-element-initializer-set coma-sign-optional

					if (Raise_stackalloc_initializer_element_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_stackalloc_initializer_element_list))
						Traverse (p_stackalloc_initializer_element_list.m_stackalloc_element_initializer_set);
					p_stackalloc_initializer_element_list.turn_inc ();
					if (Raise_stackalloc_initializer_element_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_stackalloc_initializer_element_list))
						Traverse (p_stackalloc_initializer_element_list.m_coma_sign_optional);
					p_stackalloc_initializer_element_list.turn_inc ();
					Raise_stackalloc_initializer_element_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_stackalloc_initializer_element_list);
				break;
			}
			Raise_stackalloc_initializer_element_list_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_stackalloc_initializer_element_list);
			p_stackalloc_initializer_element_list.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule stackalloc-initializer-element-list
		//

		public void TraverseCommon (stackalloc_initializer_element_list p_stackalloc_initializer_element_list)
		{
			stackalloc_initializer_element_list.production_kind kind = (stackalloc_initializer_element_list.production_kind) p_stackalloc_initializer_element_list.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_stackalloc_initializer_element_list))
			switch (kind)
			{
				case stackalloc_initializer_element_list.production_kind.g_stackalloc_initializer_element_list_1:
					// traverse syntax tree node associated with production
					// stackalloc-initializer-element-list: stackalloc-element-initializer-set coma-sign-optional

						TraverseCommon (p_stackalloc_initializer_element_list.m_stackalloc_element_initializer_set);
						TraverseCommon (p_stackalloc_initializer_element_list.m_coma_sign_optional);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_stackalloc_initializer_element_list);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule stackalloc-initializer-element-list

		//
		// create syntax tree node associated with production
		// stackalloc-initializer-element-list: stackalloc-element-initializer-set coma-sign-optional

		//

		public stackalloc_initializer_element_list stackalloc_initializer_element_list_1 (stackalloc_element_initializer_set p_stackalloc_element_initializer_set, coma_sign_optional p_coma_sign_optional)
		{
			stackalloc_initializer_element_list p_stackalloc_initializer_element_list_ref = new stackalloc_initializer_element_list(p_stackalloc_element_initializer_set, p_coma_sign_optional);
			p_stackalloc_element_initializer_set.parent = p_stackalloc_initializer_element_list_ref;
			p_coma_sign_optional.parent = p_stackalloc_initializer_element_list_ref;
			Raise_stackalloc_initializer_element_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, stackalloc_initializer_element_list.production_kind.g_stackalloc_initializer_element_list_1, p_stackalloc_initializer_element_list_ref);
			return p_stackalloc_initializer_element_list_ref;
		}
		#endregion
	};
}
