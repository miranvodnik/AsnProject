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
	// class associated with syntax rule stackalloc-initializer
	//

	[DataContract]
	public class	stackalloc_initializer : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule stackalloc-initializer
		public enum production_kind : ushort	// enumerated production(s) of syntax rule stackalloc-initializer
		{
			g_stackalloc_initializer_1 = 1,	// '{' stackalloc-initializer-element-list '}'

		};
		#endregion
		#region production markers associated with the syntax rule stackalloc-initializer

		// markers associated with production: stackalloc-initializer -> '{' stackalloc-initializer-element-list '}'

		public enum production_marker_1 : ushort
		{
			m_stackalloc_initializer_element_list,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule stackalloc-initializer

		// Constructor declaration(s) associated with production(s) of syntax rule stackalloc-initializer

		//
		// Constructor associated with the following production(s)
		// stackalloc-initializer -> '{' stackalloc-initializer-element-list '}'

		//

		public stackalloc_initializer (SyntaxTreeToken p_token, stackalloc_initializer_element_list p_stackalloc_initializer_element_list, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._stackalloc_initializer_ID, (uint) production_kind.g_stackalloc_initializer_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_lcb = p_token;
			children[1] = m_stackalloc_initializer_element_list = p_stackalloc_initializer_element_list;
			children[2] = m_rcb = p_token_1;
		}

		public stackalloc_initializer () { }

		// Copy constructor

		public stackalloc_initializer (stackalloc_initializer p_stackalloc_initializer) : base (p_stackalloc_initializer.id, p_stackalloc_initializer.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_stackalloc_initializer.appInfo;
			switch ((production_kind) p_stackalloc_initializer.kind)
			{
				case production_kind.g_stackalloc_initializer_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_lcb = (p_stackalloc_initializer.m_lcb != null) ? new SyntaxTreeToken (p_stackalloc_initializer.m_lcb) : null) != null) m_lcb.parent = this;
					if ((children [1] = m_stackalloc_initializer_element_list = (p_stackalloc_initializer.m_stackalloc_initializer_element_list != null) ? new stackalloc_initializer_element_list (p_stackalloc_initializer.m_stackalloc_initializer_element_list) : null) != null) m_stackalloc_initializer_element_list.parent = this;
					if ((children [2] = m_rcb = (p_stackalloc_initializer.m_rcb != null) ? new SyntaxTreeToken (p_stackalloc_initializer.m_rcb) : null) != null) m_rcb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "stackalloc_initializer" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new stackalloc_initializer (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_lcb?.Dispose ();
			m_stackalloc_initializer_element_list?.Dispose ();
			m_rcb?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule stackalloc-initializer

		// Content changing function(s) associated with production(s) of syntax rule stackalloc-initializer

		//
		// Content changing function associated with following production(s)
		// stackalloc-initializer -> '{' stackalloc-initializer-element-list '}'

		//

		public void change(SyntaxTreeToken p_token, stackalloc_initializer_element_list p_stackalloc_initializer_element_list, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_stackalloc_initializer_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_lcb = p_token;
			children [1] = m_stackalloc_initializer_element_list = p_stackalloc_initializer_element_list;
			children [2] = m_rcb = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule stackalloc-initializer
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_lcb != null) && m_lcb.checkInclusion (element) ||
				(m_stackalloc_initializer_element_list != null) && m_stackalloc_initializer_element_list.checkInclusion (element) ||
				(m_rcb != null) && m_rcb.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule stackalloc-initializer

		//
		// emit production tree node associated with any production of syntax rule stackalloc-initializer
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_stackalloc_initializer_1:
					// emit syntax tree node associated with production
					// stackalloc-initializer: '{' stackalloc-initializer-element-list '}'

					s += m_lcb.Emit (depth - 1);
					s += " ";
					s += m_stackalloc_initializer_element_list.Emit (depth - 1);
					s += " ";
					s += m_rcb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule stackalloc-initializer
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "stackalloc_initializer (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_stackalloc_initializer_1:
					// emit syntax tree node associated with production
					// stackalloc-initializer: '{' stackalloc-initializer-element-list '}'

					s += "lcb";
					s += ' ';
					s += m_stackalloc_initializer_element_list.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rcb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule stackalloc-initializer

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule stackalloc-initializer with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			stackalloc_initializer.production_kind kind = (stackalloc_initializer.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case stackalloc_initializer.production_kind.g_stackalloc_initializer_1:
					// traverse syntax tree node associated with production
					// stackalloc-initializer: '{' stackalloc-initializer-element-list '}'

						m_lcb.Visit (visitor, appData);
						m_stackalloc_initializer_element_list.Visit (visitor, appData);
						m_rcb.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_lcb?.reparent (this);
			m_stackalloc_initializer_element_list?.reparent (this);
			m_rcb?.reparent (this);
		}

		//
		// initialize object associated with syntax rule stackalloc-initializer
		//

		public void _init ()
		{
			m_lcb = null;
			m_stackalloc_initializer_element_list = null;
			m_rcb = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule stackalloc-initializer

		// counter of all nodes associated with syntax rule stackalloc-initializer
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule stackalloc-initializer
		[DataMember (Name = "m_lcb")] public SyntaxTreeToken m_lcb { get; private set; }
		[DataMember (Name = "m_stackalloc_initializer_element_list")] public stackalloc_initializer_element_list m_stackalloc_initializer_element_list { get; private set; }
		[DataMember (Name = "m_rcb")] public SyntaxTreeToken m_rcb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule stackalloc-initializer

		// delegate function (callback) prototype associated with syntax rule stackalloc-initializer
		public delegate bool stackalloc_initializer_Callback (SyntaxTreeCallbackReason reason, stackalloc_initializer.production_kind kind, stackalloc_initializer p_stackalloc_initializer);

		// event associated with syntax rule stackalloc-initializer
		public event stackalloc_initializer_Callback stackalloc_initializer_Event;

		// event trigger associated with syntax rule stackalloc-initializer
		public bool Raise_stackalloc_initializer_Event (SyntaxTreeCallbackReason reason, stackalloc_initializer.production_kind kind, stackalloc_initializer p_stackalloc_initializer)
		{
			bool? status = stackalloc_initializer_Event?.Invoke (reason, kind, p_stackalloc_initializer);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule stackalloc-initializer
		//
		// traverse syntax tree node associated with any production of syntax rule stackalloc-initializer
		//

		public void Traverse (stackalloc_initializer p_stackalloc_initializer)
		{
			if (p_stackalloc_initializer.isLocked())
				return;
			p_stackalloc_initializer.dolock();
			stackalloc_initializer.production_kind kind = (stackalloc_initializer.production_kind) p_stackalloc_initializer.kind;
			p_stackalloc_initializer.turn_reset ();
			if (Raise_stackalloc_initializer_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_stackalloc_initializer))
			switch (kind)
			{
				case stackalloc_initializer.production_kind.g_stackalloc_initializer_1:
					// traverse syntax tree node associated with production
					// stackalloc-initializer: '{' stackalloc-initializer-element-list '}'

					if (Raise_stackalloc_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_stackalloc_initializer))
						Traverse (p_stackalloc_initializer.m_stackalloc_initializer_element_list);
					p_stackalloc_initializer.turn_inc ();
					Raise_stackalloc_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_stackalloc_initializer);
				break;
			}
			Raise_stackalloc_initializer_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_stackalloc_initializer);
			p_stackalloc_initializer.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule stackalloc-initializer
		//

		public void TraverseCommon (stackalloc_initializer p_stackalloc_initializer)
		{
			stackalloc_initializer.production_kind kind = (stackalloc_initializer.production_kind) p_stackalloc_initializer.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_stackalloc_initializer))
			switch (kind)
			{
				case stackalloc_initializer.production_kind.g_stackalloc_initializer_1:
					// traverse syntax tree node associated with production
					// stackalloc-initializer: '{' stackalloc-initializer-element-list '}'

						TraverseCommon (p_stackalloc_initializer.m_lcb);
						TraverseCommon (p_stackalloc_initializer.m_stackalloc_initializer_element_list);
						TraverseCommon (p_stackalloc_initializer.m_rcb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_stackalloc_initializer);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule stackalloc-initializer

		//
		// create syntax tree node associated with production
		// stackalloc-initializer: '{' stackalloc-initializer-element-list '}'

		//

		public stackalloc_initializer stackalloc_initializer_1 (SyntaxTreeToken p_token, stackalloc_initializer_element_list p_stackalloc_initializer_element_list, SyntaxTreeToken p_token_1)
		{
			stackalloc_initializer p_stackalloc_initializer_ref = new stackalloc_initializer(p_token, p_stackalloc_initializer_element_list, p_token_1);
			p_token.parent = p_stackalloc_initializer_ref;
			p_stackalloc_initializer_element_list.parent = p_stackalloc_initializer_ref;
			p_token_1.parent = p_stackalloc_initializer_ref;
			Raise_stackalloc_initializer_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, stackalloc_initializer.production_kind.g_stackalloc_initializer_1, p_stackalloc_initializer_ref);
			return p_stackalloc_initializer_ref;
		}
		#endregion
	};
}
