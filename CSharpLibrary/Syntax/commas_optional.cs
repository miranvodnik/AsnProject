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
	// class associated with syntax rule commas-optional
	//

	[DataContract]
	public class	commas_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule commas-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule commas-optional
		{
			g_commas_optional_1 = 1,	// %empty

			g_commas_optional_2 = 2,	// commas

		};
		#endregion
		#region production markers associated with the syntax rule commas-optional

		// markers associated with production: commas-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: commas-optional -> commas

		public enum production_marker_2 : ushort
		{
			m_commas,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule commas-optional

		// Constructor declaration(s) associated with production(s) of syntax rule commas-optional

		//
		// Constructor associated with the following production(s)
		// commas-optional -> %empty

		//

		public commas_optional () : base ((uint) ProductionID._commas_optional_ID, (uint) production_kind.g_commas_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// commas-optional -> commas

		//

		public commas_optional (commas p_commas) : base ((uint) ProductionID._commas_optional_ID, (uint) production_kind.g_commas_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_commas = p_commas;
		}

		// Copy constructor

		public commas_optional (commas_optional p_commas_optional) : base (p_commas_optional.id, p_commas_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_commas_optional.appInfo;
			switch ((production_kind) p_commas_optional.kind)
			{
				case production_kind.g_commas_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_commas_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_commas = (p_commas_optional.m_commas != null) ? new commas (p_commas_optional.m_commas) : null) != null) m_commas.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "commas_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new commas_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_commas?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule commas-optional

		// Content changing function(s) associated with production(s) of syntax rule commas-optional

		//
		// Content changing function associated with following production(s)
		// commas-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_commas_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// commas-optional -> commas

		//

		public void change(commas p_commas)
		{
			_init ();
			this.kind = (uint) production_kind.g_commas_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_commas = p_commas;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule commas-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_commas != null) && m_commas.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule commas-optional

		//
		// emit production tree node associated with any production of syntax rule commas-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_commas_optional_1:
					// emit syntax tree node associated with production
					// commas-optional: %empty

				break;
				case production_kind.g_commas_optional_2:
					// emit syntax tree node associated with production
					// commas-optional: commas

					s += m_commas.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule commas-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "commas_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_commas_optional_1:
					// emit syntax tree node associated with production
					// commas-optional: %empty

				break;
				case production_kind.g_commas_optional_2:
					// emit syntax tree node associated with production
					// commas-optional: commas

					s += m_commas.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule commas-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule commas-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			commas_optional.production_kind kind = (commas_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case commas_optional.production_kind.g_commas_optional_1:
					// traverse syntax tree node associated with production
					// commas-optional: %empty

				break;
				case commas_optional.production_kind.g_commas_optional_2:
					// traverse syntax tree node associated with production
					// commas-optional: commas

						m_commas.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_commas?.reparent (this);
		}

		//
		// initialize object associated with syntax rule commas-optional
		//

		public void _init ()
		{
			m_commas = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule commas-optional

		// counter of all nodes associated with syntax rule commas-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule commas-optional
		[DataMember (Name = "m_commas")] public commas m_commas { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule commas-optional

		// delegate function (callback) prototype associated with syntax rule commas-optional
		public delegate bool commas_optional_Callback (SyntaxTreeCallbackReason reason, commas_optional.production_kind kind, commas_optional p_commas_optional);

		// event associated with syntax rule commas-optional
		public event commas_optional_Callback commas_optional_Event;

		// event trigger associated with syntax rule commas-optional
		public bool Raise_commas_optional_Event (SyntaxTreeCallbackReason reason, commas_optional.production_kind kind, commas_optional p_commas_optional)
		{
			bool? status = commas_optional_Event?.Invoke (reason, kind, p_commas_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule commas-optional
		//
		// traverse syntax tree node associated with any production of syntax rule commas-optional
		//

		public void Traverse (commas_optional p_commas_optional)
		{
			if (p_commas_optional.isLocked())
				return;
			p_commas_optional.dolock();
			commas_optional.production_kind kind = (commas_optional.production_kind) p_commas_optional.kind;
			p_commas_optional.turn_reset ();
			if (Raise_commas_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_commas_optional))
			switch (kind)
			{
				case commas_optional.production_kind.g_commas_optional_1:
					// traverse syntax tree node associated with production
					// commas-optional: %empty

				break;
				case commas_optional.production_kind.g_commas_optional_2:
					// traverse syntax tree node associated with production
					// commas-optional: commas

					if (Raise_commas_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_commas_optional))
						Traverse (p_commas_optional.m_commas);
					p_commas_optional.turn_inc ();
					Raise_commas_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_commas_optional);
				break;
			}
			Raise_commas_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_commas_optional);
			p_commas_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule commas-optional
		//

		public void TraverseCommon (commas_optional p_commas_optional)
		{
			commas_optional.production_kind kind = (commas_optional.production_kind) p_commas_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_commas_optional))
			switch (kind)
			{
				case commas_optional.production_kind.g_commas_optional_1:
					// traverse syntax tree node associated with production
					// commas-optional: %empty

				break;
				case commas_optional.production_kind.g_commas_optional_2:
					// traverse syntax tree node associated with production
					// commas-optional: commas

						TraverseCommon (p_commas_optional.m_commas);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_commas_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule commas-optional

		//
		// create syntax tree node associated with production
		// commas-optional: %empty

		//

		public commas_optional commas_optional_1 ()
		{
			commas_optional p_commas_optional_ref = new commas_optional();
			Raise_commas_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, commas_optional.production_kind.g_commas_optional_1, p_commas_optional_ref);
			return p_commas_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// commas-optional: commas

		//

		public commas_optional commas_optional_2 (commas p_commas)
		{
			commas_optional p_commas_optional_ref = new commas_optional(p_commas);
			p_commas.parent = p_commas_optional_ref;
			Raise_commas_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, commas_optional.production_kind.g_commas_optional_2, p_commas_optional_ref);
			return p_commas_optional_ref;
		}
		#endregion
	};
}
