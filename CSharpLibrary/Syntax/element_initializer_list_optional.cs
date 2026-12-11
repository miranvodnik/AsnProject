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
	// class associated with syntax rule element-initializer-list-optional
	//

	[DataContract]
	public class	element_initializer_list_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule element-initializer-list-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule element-initializer-list-optional
		{
			g_element_initializer_list_optional_1 = 1,	// %empty

			g_element_initializer_list_optional_2 = 2,	// element-initializer-list

		};
		#endregion
		#region production markers associated with the syntax rule element-initializer-list-optional

		// markers associated with production: element-initializer-list-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: element-initializer-list-optional -> element-initializer-list

		public enum production_marker_2 : ushort
		{
			m_element_initializer_list,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule element-initializer-list-optional

		// Constructor declaration(s) associated with production(s) of syntax rule element-initializer-list-optional

		//
		// Constructor associated with the following production(s)
		// element-initializer-list-optional -> %empty

		//

		public element_initializer_list_optional () : base ((uint) ProductionID._element_initializer_list_optional_ID, (uint) production_kind.g_element_initializer_list_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// element-initializer-list-optional -> element-initializer-list

		//

		public element_initializer_list_optional (element_initializer_list p_element_initializer_list) : base ((uint) ProductionID._element_initializer_list_optional_ID, (uint) production_kind.g_element_initializer_list_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_element_initializer_list = p_element_initializer_list;
		}

		// Copy constructor

		public element_initializer_list_optional (element_initializer_list_optional p_element_initializer_list_optional) : base (p_element_initializer_list_optional.id, p_element_initializer_list_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_element_initializer_list_optional.appInfo;
			switch ((production_kind) p_element_initializer_list_optional.kind)
			{
				case production_kind.g_element_initializer_list_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_element_initializer_list_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_element_initializer_list = (p_element_initializer_list_optional.m_element_initializer_list != null) ? new element_initializer_list (p_element_initializer_list_optional.m_element_initializer_list) : null) != null) m_element_initializer_list.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "element_initializer_list_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new element_initializer_list_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_element_initializer_list?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule element-initializer-list-optional

		// Content changing function(s) associated with production(s) of syntax rule element-initializer-list-optional

		//
		// Content changing function associated with following production(s)
		// element-initializer-list-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_element_initializer_list_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// element-initializer-list-optional -> element-initializer-list

		//

		public void change(element_initializer_list p_element_initializer_list)
		{
			_init ();
			this.kind = (uint) production_kind.g_element_initializer_list_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_element_initializer_list = p_element_initializer_list;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule element-initializer-list-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_element_initializer_list != null) && m_element_initializer_list.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule element-initializer-list-optional

		//
		// emit production tree node associated with any production of syntax rule element-initializer-list-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_element_initializer_list_optional_1:
					// emit syntax tree node associated with production
					// element-initializer-list-optional: %empty

				break;
				case production_kind.g_element_initializer_list_optional_2:
					// emit syntax tree node associated with production
					// element-initializer-list-optional: element-initializer-list

					s += m_element_initializer_list.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule element-initializer-list-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "element_initializer_list_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_element_initializer_list_optional_1:
					// emit syntax tree node associated with production
					// element-initializer-list-optional: %empty

				break;
				case production_kind.g_element_initializer_list_optional_2:
					// emit syntax tree node associated with production
					// element-initializer-list-optional: element-initializer-list

					s += m_element_initializer_list.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule element-initializer-list-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule element-initializer-list-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			element_initializer_list_optional.production_kind kind = (element_initializer_list_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case element_initializer_list_optional.production_kind.g_element_initializer_list_optional_1:
					// traverse syntax tree node associated with production
					// element-initializer-list-optional: %empty

				break;
				case element_initializer_list_optional.production_kind.g_element_initializer_list_optional_2:
					// traverse syntax tree node associated with production
					// element-initializer-list-optional: element-initializer-list

						m_element_initializer_list.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_element_initializer_list?.reparent (this);
		}

		//
		// initialize object associated with syntax rule element-initializer-list-optional
		//

		public void _init ()
		{
			m_element_initializer_list = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule element-initializer-list-optional

		// counter of all nodes associated with syntax rule element-initializer-list-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule element-initializer-list-optional
		[DataMember (Name = "m_element_initializer_list")] public element_initializer_list m_element_initializer_list { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule element-initializer-list-optional

		// delegate function (callback) prototype associated with syntax rule element-initializer-list-optional
		public delegate bool element_initializer_list_optional_Callback (SyntaxTreeCallbackReason reason, element_initializer_list_optional.production_kind kind, element_initializer_list_optional p_element_initializer_list_optional);

		// event associated with syntax rule element-initializer-list-optional
		public event element_initializer_list_optional_Callback element_initializer_list_optional_Event;

		// event trigger associated with syntax rule element-initializer-list-optional
		public bool Raise_element_initializer_list_optional_Event (SyntaxTreeCallbackReason reason, element_initializer_list_optional.production_kind kind, element_initializer_list_optional p_element_initializer_list_optional)
		{
			bool? status = element_initializer_list_optional_Event?.Invoke (reason, kind, p_element_initializer_list_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule element-initializer-list-optional
		//
		// traverse syntax tree node associated with any production of syntax rule element-initializer-list-optional
		//

		public void Traverse (element_initializer_list_optional p_element_initializer_list_optional)
		{
			if (p_element_initializer_list_optional.isLocked())
				return;
			p_element_initializer_list_optional.dolock();
			element_initializer_list_optional.production_kind kind = (element_initializer_list_optional.production_kind) p_element_initializer_list_optional.kind;
			p_element_initializer_list_optional.turn_reset ();
			if (Raise_element_initializer_list_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_element_initializer_list_optional))
			switch (kind)
			{
				case element_initializer_list_optional.production_kind.g_element_initializer_list_optional_1:
					// traverse syntax tree node associated with production
					// element-initializer-list-optional: %empty

				break;
				case element_initializer_list_optional.production_kind.g_element_initializer_list_optional_2:
					// traverse syntax tree node associated with production
					// element-initializer-list-optional: element-initializer-list

					if (Raise_element_initializer_list_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_element_initializer_list_optional))
						Traverse (p_element_initializer_list_optional.m_element_initializer_list);
					p_element_initializer_list_optional.turn_inc ();
					Raise_element_initializer_list_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_element_initializer_list_optional);
				break;
			}
			Raise_element_initializer_list_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_element_initializer_list_optional);
			p_element_initializer_list_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule element-initializer-list-optional
		//

		public void TraverseCommon (element_initializer_list_optional p_element_initializer_list_optional)
		{
			element_initializer_list_optional.production_kind kind = (element_initializer_list_optional.production_kind) p_element_initializer_list_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_element_initializer_list_optional))
			switch (kind)
			{
				case element_initializer_list_optional.production_kind.g_element_initializer_list_optional_1:
					// traverse syntax tree node associated with production
					// element-initializer-list-optional: %empty

				break;
				case element_initializer_list_optional.production_kind.g_element_initializer_list_optional_2:
					// traverse syntax tree node associated with production
					// element-initializer-list-optional: element-initializer-list

						TraverseCommon (p_element_initializer_list_optional.m_element_initializer_list);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_element_initializer_list_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule element-initializer-list-optional

		//
		// create syntax tree node associated with production
		// element-initializer-list-optional: %empty

		//

		public element_initializer_list_optional element_initializer_list_optional_1 ()
		{
			element_initializer_list_optional p_element_initializer_list_optional_ref = new element_initializer_list_optional();
			Raise_element_initializer_list_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, element_initializer_list_optional.production_kind.g_element_initializer_list_optional_1, p_element_initializer_list_optional_ref);
			return p_element_initializer_list_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// element-initializer-list-optional: element-initializer-list

		//

		public element_initializer_list_optional element_initializer_list_optional_2 (element_initializer_list p_element_initializer_list)
		{
			element_initializer_list_optional p_element_initializer_list_optional_ref = new element_initializer_list_optional(p_element_initializer_list);
			p_element_initializer_list.parent = p_element_initializer_list_optional_ref;
			Raise_element_initializer_list_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, element_initializer_list_optional.production_kind.g_element_initializer_list_optional_2, p_element_initializer_list_optional_ref);
			return p_element_initializer_list_optional_ref;
		}
		#endregion
	};
}
