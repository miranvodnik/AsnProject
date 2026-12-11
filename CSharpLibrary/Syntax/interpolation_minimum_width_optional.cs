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
	// class associated with syntax rule interpolation-minimum-width-optional
	//

	[DataContract]
	public class	interpolation_minimum_width_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule interpolation-minimum-width-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule interpolation-minimum-width-optional
		{
			g_interpolation_minimum_width_optional_1 = 1,	// %empty

			g_interpolation_minimum_width_optional_2 = 2,	// interpolation-minimum-width

		};
		#endregion
		#region production markers associated with the syntax rule interpolation-minimum-width-optional

		// markers associated with production: interpolation-minimum-width-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: interpolation-minimum-width-optional -> interpolation-minimum-width

		public enum production_marker_2 : ushort
		{
			m_interpolation_minimum_width,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule interpolation-minimum-width-optional

		// Constructor declaration(s) associated with production(s) of syntax rule interpolation-minimum-width-optional

		//
		// Constructor associated with the following production(s)
		// interpolation-minimum-width-optional -> %empty

		//

		public interpolation_minimum_width_optional () : base ((uint) ProductionID._interpolation_minimum_width_optional_ID, (uint) production_kind.g_interpolation_minimum_width_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// interpolation-minimum-width-optional -> interpolation-minimum-width

		//

		public interpolation_minimum_width_optional (interpolation_minimum_width p_interpolation_minimum_width) : base ((uint) ProductionID._interpolation_minimum_width_optional_ID, (uint) production_kind.g_interpolation_minimum_width_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_interpolation_minimum_width = p_interpolation_minimum_width;
		}

		// Copy constructor

		public interpolation_minimum_width_optional (interpolation_minimum_width_optional p_interpolation_minimum_width_optional) : base (p_interpolation_minimum_width_optional.id, p_interpolation_minimum_width_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_interpolation_minimum_width_optional.appInfo;
			switch ((production_kind) p_interpolation_minimum_width_optional.kind)
			{
				case production_kind.g_interpolation_minimum_width_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_interpolation_minimum_width_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_interpolation_minimum_width = (p_interpolation_minimum_width_optional.m_interpolation_minimum_width != null) ? new interpolation_minimum_width (p_interpolation_minimum_width_optional.m_interpolation_minimum_width) : null) != null) m_interpolation_minimum_width.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "interpolation_minimum_width_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new interpolation_minimum_width_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_interpolation_minimum_width?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule interpolation-minimum-width-optional

		// Content changing function(s) associated with production(s) of syntax rule interpolation-minimum-width-optional

		//
		// Content changing function associated with following production(s)
		// interpolation-minimum-width-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_interpolation_minimum_width_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// interpolation-minimum-width-optional -> interpolation-minimum-width

		//

		public void change(interpolation_minimum_width p_interpolation_minimum_width)
		{
			_init ();
			this.kind = (uint) production_kind.g_interpolation_minimum_width_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_interpolation_minimum_width = p_interpolation_minimum_width;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule interpolation-minimum-width-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_interpolation_minimum_width != null) && m_interpolation_minimum_width.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule interpolation-minimum-width-optional

		//
		// emit production tree node associated with any production of syntax rule interpolation-minimum-width-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_interpolation_minimum_width_optional_1:
					// emit syntax tree node associated with production
					// interpolation-minimum-width-optional: %empty

				break;
				case production_kind.g_interpolation_minimum_width_optional_2:
					// emit syntax tree node associated with production
					// interpolation-minimum-width-optional: interpolation-minimum-width

					s += m_interpolation_minimum_width.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule interpolation-minimum-width-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "interpolation_minimum_width_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_interpolation_minimum_width_optional_1:
					// emit syntax tree node associated with production
					// interpolation-minimum-width-optional: %empty

				break;
				case production_kind.g_interpolation_minimum_width_optional_2:
					// emit syntax tree node associated with production
					// interpolation-minimum-width-optional: interpolation-minimum-width

					s += m_interpolation_minimum_width.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule interpolation-minimum-width-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule interpolation-minimum-width-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			interpolation_minimum_width_optional.production_kind kind = (interpolation_minimum_width_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case interpolation_minimum_width_optional.production_kind.g_interpolation_minimum_width_optional_1:
					// traverse syntax tree node associated with production
					// interpolation-minimum-width-optional: %empty

				break;
				case interpolation_minimum_width_optional.production_kind.g_interpolation_minimum_width_optional_2:
					// traverse syntax tree node associated with production
					// interpolation-minimum-width-optional: interpolation-minimum-width

						m_interpolation_minimum_width.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_interpolation_minimum_width?.reparent (this);
		}

		//
		// initialize object associated with syntax rule interpolation-minimum-width-optional
		//

		public void _init ()
		{
			m_interpolation_minimum_width = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule interpolation-minimum-width-optional

		// counter of all nodes associated with syntax rule interpolation-minimum-width-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule interpolation-minimum-width-optional
		[DataMember (Name = "m_interpolation_minimum_width")] public interpolation_minimum_width m_interpolation_minimum_width { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule interpolation-minimum-width-optional

		// delegate function (callback) prototype associated with syntax rule interpolation-minimum-width-optional
		public delegate bool interpolation_minimum_width_optional_Callback (SyntaxTreeCallbackReason reason, interpolation_minimum_width_optional.production_kind kind, interpolation_minimum_width_optional p_interpolation_minimum_width_optional);

		// event associated with syntax rule interpolation-minimum-width-optional
		public event interpolation_minimum_width_optional_Callback interpolation_minimum_width_optional_Event;

		// event trigger associated with syntax rule interpolation-minimum-width-optional
		public bool Raise_interpolation_minimum_width_optional_Event (SyntaxTreeCallbackReason reason, interpolation_minimum_width_optional.production_kind kind, interpolation_minimum_width_optional p_interpolation_minimum_width_optional)
		{
			bool? status = interpolation_minimum_width_optional_Event?.Invoke (reason, kind, p_interpolation_minimum_width_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule interpolation-minimum-width-optional
		//
		// traverse syntax tree node associated with any production of syntax rule interpolation-minimum-width-optional
		//

		public void Traverse (interpolation_minimum_width_optional p_interpolation_minimum_width_optional)
		{
			if (p_interpolation_minimum_width_optional.isLocked())
				return;
			p_interpolation_minimum_width_optional.dolock();
			interpolation_minimum_width_optional.production_kind kind = (interpolation_minimum_width_optional.production_kind) p_interpolation_minimum_width_optional.kind;
			p_interpolation_minimum_width_optional.turn_reset ();
			if (Raise_interpolation_minimum_width_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_interpolation_minimum_width_optional))
			switch (kind)
			{
				case interpolation_minimum_width_optional.production_kind.g_interpolation_minimum_width_optional_1:
					// traverse syntax tree node associated with production
					// interpolation-minimum-width-optional: %empty

				break;
				case interpolation_minimum_width_optional.production_kind.g_interpolation_minimum_width_optional_2:
					// traverse syntax tree node associated with production
					// interpolation-minimum-width-optional: interpolation-minimum-width

					if (Raise_interpolation_minimum_width_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interpolation_minimum_width_optional))
						Traverse (p_interpolation_minimum_width_optional.m_interpolation_minimum_width);
					p_interpolation_minimum_width_optional.turn_inc ();
					Raise_interpolation_minimum_width_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interpolation_minimum_width_optional);
				break;
			}
			Raise_interpolation_minimum_width_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_interpolation_minimum_width_optional);
			p_interpolation_minimum_width_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule interpolation-minimum-width-optional
		//

		public void TraverseCommon (interpolation_minimum_width_optional p_interpolation_minimum_width_optional)
		{
			interpolation_minimum_width_optional.production_kind kind = (interpolation_minimum_width_optional.production_kind) p_interpolation_minimum_width_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_interpolation_minimum_width_optional))
			switch (kind)
			{
				case interpolation_minimum_width_optional.production_kind.g_interpolation_minimum_width_optional_1:
					// traverse syntax tree node associated with production
					// interpolation-minimum-width-optional: %empty

				break;
				case interpolation_minimum_width_optional.production_kind.g_interpolation_minimum_width_optional_2:
					// traverse syntax tree node associated with production
					// interpolation-minimum-width-optional: interpolation-minimum-width

						TraverseCommon (p_interpolation_minimum_width_optional.m_interpolation_minimum_width);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_interpolation_minimum_width_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule interpolation-minimum-width-optional

		//
		// create syntax tree node associated with production
		// interpolation-minimum-width-optional: %empty

		//

		public interpolation_minimum_width_optional interpolation_minimum_width_optional_1 ()
		{
			interpolation_minimum_width_optional p_interpolation_minimum_width_optional_ref = new interpolation_minimum_width_optional();
			Raise_interpolation_minimum_width_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interpolation_minimum_width_optional.production_kind.g_interpolation_minimum_width_optional_1, p_interpolation_minimum_width_optional_ref);
			return p_interpolation_minimum_width_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// interpolation-minimum-width-optional: interpolation-minimum-width

		//

		public interpolation_minimum_width_optional interpolation_minimum_width_optional_2 (interpolation_minimum_width p_interpolation_minimum_width)
		{
			interpolation_minimum_width_optional p_interpolation_minimum_width_optional_ref = new interpolation_minimum_width_optional(p_interpolation_minimum_width);
			p_interpolation_minimum_width.parent = p_interpolation_minimum_width_optional_ref;
			Raise_interpolation_minimum_width_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interpolation_minimum_width_optional.production_kind.g_interpolation_minimum_width_optional_2, p_interpolation_minimum_width_optional_ref);
			return p_interpolation_minimum_width_optional_ref;
		}
		#endregion
	};
}
