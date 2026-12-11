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
	// class associated with syntax rule ordering-direction
	//

	[DataContract]
	public class	ordering_direction : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule ordering-direction
		public enum production_kind : ushort	// enumerated production(s) of syntax rule ordering-direction
		{
			g_ordering_direction_1 = 1,	// ascending

			g_ordering_direction_2 = 2,	// descending

		};
		#endregion
		#region production markers associated with the syntax rule ordering-direction

		// markers associated with production: ordering-direction -> ascending

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: ordering-direction -> descending

		public enum production_marker_2 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule ordering-direction

		// Constructor declaration(s) associated with production(s) of syntax rule ordering-direction

		//
		// Constructor associated with the following production(s)
		// ordering-direction -> ascending

		// ordering-direction -> descending

		//

		public ordering_direction (SyntaxTreeToken p_token, int kind) : base ((uint) ProductionID._ordering_direction_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_ordering_direction_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_ascending = p_token;
				break;
			case production_kind.g_ordering_direction_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_descending = p_token;
				break;
			default:
				{
					string[] args = new string[] { "ordering_direction" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		public ordering_direction () { }

		// Copy constructor

		public ordering_direction (ordering_direction p_ordering_direction) : base (p_ordering_direction.id, p_ordering_direction.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_ordering_direction.appInfo;
			switch ((production_kind) p_ordering_direction.kind)
			{
				case production_kind.g_ordering_direction_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_ascending = (p_ordering_direction.m_ascending != null) ? new SyntaxTreeToken (p_ordering_direction.m_ascending) : null) != null) m_ascending.parent = this;
					break;
				case production_kind.g_ordering_direction_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_descending = (p_ordering_direction.m_descending != null) ? new SyntaxTreeToken (p_ordering_direction.m_descending) : null) != null) m_descending.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "ordering_direction" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new ordering_direction (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_ascending?.Dispose ();
			m_descending?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule ordering-direction

		// Content changing function(s) associated with production(s) of syntax rule ordering-direction

		//
		// Content changing function associated with following production(s)
		// ordering-direction -> ascending

		// ordering-direction -> descending

		//

		public void change(SyntaxTreeToken p_token, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_ordering_direction_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_ascending = p_token;
				break;
			case production_kind.g_ordering_direction_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_descending = p_token;
				break;
			default:
				{
					string[] args = new string[] { "ordering_direction" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule ordering-direction
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_ascending != null) && m_ascending.checkInclusion (element) ||
				(m_descending != null) && m_descending.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule ordering-direction

		//
		// emit production tree node associated with any production of syntax rule ordering-direction
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_ordering_direction_1:
					// emit syntax tree node associated with production
					// ordering-direction: ascending

					s += m_ascending.Emit (depth - 1);
				break;
				case production_kind.g_ordering_direction_2:
					// emit syntax tree node associated with production
					// ordering-direction: descending

					s += m_descending.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule ordering-direction
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "ordering_direction (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_ordering_direction_1:
					// emit syntax tree node associated with production
					// ordering-direction: ascending

					s += "ascending";
				break;
				case production_kind.g_ordering_direction_2:
					// emit syntax tree node associated with production
					// ordering-direction: descending

					s += "descending";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule ordering-direction

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule ordering-direction with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			ordering_direction.production_kind kind = (ordering_direction.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case ordering_direction.production_kind.g_ordering_direction_1:
					// traverse syntax tree node associated with production
					// ordering-direction: ascending

						m_ascending.Visit (visitor, appData);
				break;
				case ordering_direction.production_kind.g_ordering_direction_2:
					// traverse syntax tree node associated with production
					// ordering-direction: descending

						m_descending.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_ascending?.reparent (this);
			m_descending?.reparent (this);
		}

		//
		// initialize object associated with syntax rule ordering-direction
		//

		public void _init ()
		{
			m_ascending = null;
			m_descending = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule ordering-direction

		// counter of all nodes associated with syntax rule ordering-direction
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule ordering-direction
		[DataMember (Name = "m_ascending")] public SyntaxTreeToken m_ascending { get; private set; }
		[DataMember (Name = "m_descending")] public SyntaxTreeToken m_descending { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule ordering-direction

		// delegate function (callback) prototype associated with syntax rule ordering-direction
		public delegate bool ordering_direction_Callback (SyntaxTreeCallbackReason reason, ordering_direction.production_kind kind, ordering_direction p_ordering_direction);

		// event associated with syntax rule ordering-direction
		public event ordering_direction_Callback ordering_direction_Event;

		// event trigger associated with syntax rule ordering-direction
		public bool Raise_ordering_direction_Event (SyntaxTreeCallbackReason reason, ordering_direction.production_kind kind, ordering_direction p_ordering_direction)
		{
			bool? status = ordering_direction_Event?.Invoke (reason, kind, p_ordering_direction);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule ordering-direction
		//
		// traverse syntax tree node associated with any production of syntax rule ordering-direction
		//

		public void Traverse (ordering_direction p_ordering_direction)
		{
			if (p_ordering_direction.isLocked())
				return;
			p_ordering_direction.dolock();
			ordering_direction.production_kind kind = (ordering_direction.production_kind) p_ordering_direction.kind;
			p_ordering_direction.turn_reset ();
			if (Raise_ordering_direction_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_ordering_direction))
			switch (kind)
			{
				case ordering_direction.production_kind.g_ordering_direction_1:
					// traverse syntax tree node associated with production
					// ordering-direction: ascending

				break;
				case ordering_direction.production_kind.g_ordering_direction_2:
					// traverse syntax tree node associated with production
					// ordering-direction: descending

				break;
			}
			Raise_ordering_direction_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_ordering_direction);
			p_ordering_direction.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule ordering-direction
		//

		public void TraverseCommon (ordering_direction p_ordering_direction)
		{
			ordering_direction.production_kind kind = (ordering_direction.production_kind) p_ordering_direction.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_ordering_direction))
			switch (kind)
			{
				case ordering_direction.production_kind.g_ordering_direction_1:
					// traverse syntax tree node associated with production
					// ordering-direction: ascending

						TraverseCommon (p_ordering_direction.m_ascending);
				break;
				case ordering_direction.production_kind.g_ordering_direction_2:
					// traverse syntax tree node associated with production
					// ordering-direction: descending

						TraverseCommon (p_ordering_direction.m_descending);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_ordering_direction);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule ordering-direction

		//
		// create syntax tree node associated with production
		// ordering-direction: ascending

		//

		public ordering_direction ordering_direction_1 (SyntaxTreeToken p_token)
		{
			ordering_direction p_ordering_direction_ref = new ordering_direction(p_token, 1);
			p_token.parent = p_ordering_direction_ref;
			Raise_ordering_direction_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, ordering_direction.production_kind.g_ordering_direction_1, p_ordering_direction_ref);
			return p_ordering_direction_ref;
		}

		//
		// create syntax tree node associated with production
		// ordering-direction: descending

		//

		public ordering_direction ordering_direction_2 (SyntaxTreeToken p_token)
		{
			ordering_direction p_ordering_direction_ref = new ordering_direction(p_token, 2);
			p_token.parent = p_ordering_direction_ref;
			Raise_ordering_direction_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, ordering_direction.production_kind.g_ordering_direction_2, p_ordering_direction_ref);
			return p_ordering_direction_ref;
		}
		#endregion
	};
}
