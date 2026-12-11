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
	// class associated with syntax rule default-argument-optional
	//

	[DataContract]
	public class	default_argument_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule default-argument-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule default-argument-optional
		{
			g_default_argument_optional_1 = 1,	// %empty

			g_default_argument_optional_2 = 2,	// default-argument

		};
		#endregion
		#region production markers associated with the syntax rule default-argument-optional

		// markers associated with production: default-argument-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: default-argument-optional -> default-argument

		public enum production_marker_2 : ushort
		{
			m_default_argument,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule default-argument-optional

		// Constructor declaration(s) associated with production(s) of syntax rule default-argument-optional

		//
		// Constructor associated with the following production(s)
		// default-argument-optional -> %empty

		//

		public default_argument_optional () : base ((uint) ProductionID._default_argument_optional_ID, (uint) production_kind.g_default_argument_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// default-argument-optional -> default-argument

		//

		public default_argument_optional (default_argument p_default_argument) : base ((uint) ProductionID._default_argument_optional_ID, (uint) production_kind.g_default_argument_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_default_argument = p_default_argument;
		}

		// Copy constructor

		public default_argument_optional (default_argument_optional p_default_argument_optional) : base (p_default_argument_optional.id, p_default_argument_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_default_argument_optional.appInfo;
			switch ((production_kind) p_default_argument_optional.kind)
			{
				case production_kind.g_default_argument_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_default_argument_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_default_argument = (p_default_argument_optional.m_default_argument != null) ? new default_argument (p_default_argument_optional.m_default_argument) : null) != null) m_default_argument.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "default_argument_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new default_argument_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_default_argument?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule default-argument-optional

		// Content changing function(s) associated with production(s) of syntax rule default-argument-optional

		//
		// Content changing function associated with following production(s)
		// default-argument-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_default_argument_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// default-argument-optional -> default-argument

		//

		public void change(default_argument p_default_argument)
		{
			_init ();
			this.kind = (uint) production_kind.g_default_argument_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_default_argument = p_default_argument;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule default-argument-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_default_argument != null) && m_default_argument.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule default-argument-optional

		//
		// emit production tree node associated with any production of syntax rule default-argument-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_default_argument_optional_1:
					// emit syntax tree node associated with production
					// default-argument-optional: %empty

				break;
				case production_kind.g_default_argument_optional_2:
					// emit syntax tree node associated with production
					// default-argument-optional: default-argument

					s += m_default_argument.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule default-argument-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "default_argument_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_default_argument_optional_1:
					// emit syntax tree node associated with production
					// default-argument-optional: %empty

				break;
				case production_kind.g_default_argument_optional_2:
					// emit syntax tree node associated with production
					// default-argument-optional: default-argument

					s += m_default_argument.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule default-argument-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule default-argument-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			default_argument_optional.production_kind kind = (default_argument_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case default_argument_optional.production_kind.g_default_argument_optional_1:
					// traverse syntax tree node associated with production
					// default-argument-optional: %empty

				break;
				case default_argument_optional.production_kind.g_default_argument_optional_2:
					// traverse syntax tree node associated with production
					// default-argument-optional: default-argument

						m_default_argument.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_default_argument?.reparent (this);
		}

		//
		// initialize object associated with syntax rule default-argument-optional
		//

		public void _init ()
		{
			m_default_argument = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule default-argument-optional

		// counter of all nodes associated with syntax rule default-argument-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule default-argument-optional
		[DataMember (Name = "m_default_argument")] public default_argument m_default_argument { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule default-argument-optional

		// delegate function (callback) prototype associated with syntax rule default-argument-optional
		public delegate bool default_argument_optional_Callback (SyntaxTreeCallbackReason reason, default_argument_optional.production_kind kind, default_argument_optional p_default_argument_optional);

		// event associated with syntax rule default-argument-optional
		public event default_argument_optional_Callback default_argument_optional_Event;

		// event trigger associated with syntax rule default-argument-optional
		public bool Raise_default_argument_optional_Event (SyntaxTreeCallbackReason reason, default_argument_optional.production_kind kind, default_argument_optional p_default_argument_optional)
		{
			bool? status = default_argument_optional_Event?.Invoke (reason, kind, p_default_argument_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule default-argument-optional
		//
		// traverse syntax tree node associated with any production of syntax rule default-argument-optional
		//

		public void Traverse (default_argument_optional p_default_argument_optional)
		{
			if (p_default_argument_optional.isLocked())
				return;
			p_default_argument_optional.dolock();
			default_argument_optional.production_kind kind = (default_argument_optional.production_kind) p_default_argument_optional.kind;
			p_default_argument_optional.turn_reset ();
			if (Raise_default_argument_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_default_argument_optional))
			switch (kind)
			{
				case default_argument_optional.production_kind.g_default_argument_optional_1:
					// traverse syntax tree node associated with production
					// default-argument-optional: %empty

				break;
				case default_argument_optional.production_kind.g_default_argument_optional_2:
					// traverse syntax tree node associated with production
					// default-argument-optional: default-argument

					if (Raise_default_argument_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_default_argument_optional))
						Traverse (p_default_argument_optional.m_default_argument);
					p_default_argument_optional.turn_inc ();
					Raise_default_argument_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_default_argument_optional);
				break;
			}
			Raise_default_argument_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_default_argument_optional);
			p_default_argument_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule default-argument-optional
		//

		public void TraverseCommon (default_argument_optional p_default_argument_optional)
		{
			default_argument_optional.production_kind kind = (default_argument_optional.production_kind) p_default_argument_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_default_argument_optional))
			switch (kind)
			{
				case default_argument_optional.production_kind.g_default_argument_optional_1:
					// traverse syntax tree node associated with production
					// default-argument-optional: %empty

				break;
				case default_argument_optional.production_kind.g_default_argument_optional_2:
					// traverse syntax tree node associated with production
					// default-argument-optional: default-argument

						TraverseCommon (p_default_argument_optional.m_default_argument);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_default_argument_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule default-argument-optional

		//
		// create syntax tree node associated with production
		// default-argument-optional: %empty

		//

		public default_argument_optional default_argument_optional_1 ()
		{
			default_argument_optional p_default_argument_optional_ref = new default_argument_optional();
			Raise_default_argument_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, default_argument_optional.production_kind.g_default_argument_optional_1, p_default_argument_optional_ref);
			return p_default_argument_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// default-argument-optional: default-argument

		//

		public default_argument_optional default_argument_optional_2 (default_argument p_default_argument)
		{
			default_argument_optional p_default_argument_optional_ref = new default_argument_optional(p_default_argument);
			p_default_argument.parent = p_default_argument_optional_ref;
			Raise_default_argument_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, default_argument_optional.production_kind.g_default_argument_optional_2, p_default_argument_optional_ref);
			return p_default_argument_optional_ref;
		}
		#endregion
	};
}
