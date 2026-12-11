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
	// class associated with syntax rule Interpolated-Verbatim-String-Mid-optional-set
	//

	[DataContract]
	public class	Interpolated_Verbatim_String_Mid_optional_set : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule Interpolated-Verbatim-String-Mid-optional-set
		public enum production_kind : ushort	// enumerated production(s) of syntax rule Interpolated-Verbatim-String-Mid-optional-set
		{
			g_Interpolated_Verbatim_String_Mid_optional_set_1 = 1,	// Interpolated-Verbatim-String-Mid-optional

			g_Interpolated_Verbatim_String_Mid_optional_set_2 = 2,	// Interpolated-Verbatim-String-Mid-optional-set '{' verbatim_interpolation '}' Interpolated-Verbatim-String-Mid-optional

		};
		#endregion
		#region production markers associated with the syntax rule Interpolated-Verbatim-String-Mid-optional-set

		// markers associated with production: Interpolated-Verbatim-String-Mid-optional-set -> Interpolated-Verbatim-String-Mid-optional

		public enum production_marker_1 : ushort
		{
			m_Interpolated_Verbatim_String_Mid_optional,
			final
		};

		// markers associated with production: Interpolated-Verbatim-String-Mid-optional-set -> Interpolated-Verbatim-String-Mid-optional-set '{' verbatim_interpolation '}' Interpolated-Verbatim-String-Mid-optional

		public enum production_marker_2 : ushort
		{
			m_Interpolated_Verbatim_String_Mid_optional_set,
			m_verbatim_interpolation,
			m_Interpolated_Verbatim_String_Mid_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule Interpolated-Verbatim-String-Mid-optional-set

		// Constructor declaration(s) associated with production(s) of syntax rule Interpolated-Verbatim-String-Mid-optional-set

		//
		// Constructor associated with the following production(s)
		// Interpolated-Verbatim-String-Mid-optional-set -> Interpolated-Verbatim-String-Mid-optional

		//

		public Interpolated_Verbatim_String_Mid_optional_set (Interpolated_Verbatim_String_Mid_optional p_Interpolated_Verbatim_String_Mid_optional) : base ((uint) ProductionID._Interpolated_Verbatim_String_Mid_optional_set_ID, (uint) production_kind.g_Interpolated_Verbatim_String_Mid_optional_set_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_Interpolated_Verbatim_String_Mid_optional = p_Interpolated_Verbatim_String_Mid_optional;
		}

		//
		// Constructor associated with the following production(s)
		// Interpolated-Verbatim-String-Mid-optional-set -> Interpolated-Verbatim-String-Mid-optional-set '{' verbatim_interpolation '}' Interpolated-Verbatim-String-Mid-optional

		//

		public Interpolated_Verbatim_String_Mid_optional_set (Interpolated_Verbatim_String_Mid_optional_set p_Interpolated_Verbatim_String_Mid_optional_set, SyntaxTreeToken p_token, verbatim_interpolation p_verbatim_interpolation, SyntaxTreeToken p_token_1, Interpolated_Verbatim_String_Mid_optional p_Interpolated_Verbatim_String_Mid_optional) : base ((uint) ProductionID._Interpolated_Verbatim_String_Mid_optional_set_ID, (uint) production_kind.g_Interpolated_Verbatim_String_Mid_optional_set_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children[0] = m_Interpolated_Verbatim_String_Mid_optional_set = p_Interpolated_Verbatim_String_Mid_optional_set;
			children[1] = m_lcb = p_token;
			children[2] = m_verbatim_interpolation = p_verbatim_interpolation;
			children[3] = m_rcb = p_token_1;
			children[4] = m_Interpolated_Verbatim_String_Mid_optional = p_Interpolated_Verbatim_String_Mid_optional;
		}

		public Interpolated_Verbatim_String_Mid_optional_set () { }

		// Copy constructor

		public Interpolated_Verbatim_String_Mid_optional_set (Interpolated_Verbatim_String_Mid_optional_set p_Interpolated_Verbatim_String_Mid_optional_set) : base (p_Interpolated_Verbatim_String_Mid_optional_set.id, p_Interpolated_Verbatim_String_Mid_optional_set.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_Interpolated_Verbatim_String_Mid_optional_set.appInfo;
			switch ((production_kind) p_Interpolated_Verbatim_String_Mid_optional_set.kind)
			{
				case production_kind.g_Interpolated_Verbatim_String_Mid_optional_set_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_Interpolated_Verbatim_String_Mid_optional = (p_Interpolated_Verbatim_String_Mid_optional_set.m_Interpolated_Verbatim_String_Mid_optional != null) ? new Interpolated_Verbatim_String_Mid_optional (p_Interpolated_Verbatim_String_Mid_optional_set.m_Interpolated_Verbatim_String_Mid_optional) : null) != null) m_Interpolated_Verbatim_String_Mid_optional.parent = this;
					break;
				case production_kind.g_Interpolated_Verbatim_String_Mid_optional_set_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
					if ((children [0] = m_Interpolated_Verbatim_String_Mid_optional_set = (p_Interpolated_Verbatim_String_Mid_optional_set.m_Interpolated_Verbatim_String_Mid_optional_set != null) ? new Interpolated_Verbatim_String_Mid_optional_set (p_Interpolated_Verbatim_String_Mid_optional_set.m_Interpolated_Verbatim_String_Mid_optional_set) : null) != null) m_Interpolated_Verbatim_String_Mid_optional_set.parent = this;
					if ((children [1] = m_lcb = (p_Interpolated_Verbatim_String_Mid_optional_set.m_lcb != null) ? new SyntaxTreeToken (p_Interpolated_Verbatim_String_Mid_optional_set.m_lcb) : null) != null) m_lcb.parent = this;
					if ((children [2] = m_verbatim_interpolation = (p_Interpolated_Verbatim_String_Mid_optional_set.m_verbatim_interpolation != null) ? new verbatim_interpolation (p_Interpolated_Verbatim_String_Mid_optional_set.m_verbatim_interpolation) : null) != null) m_verbatim_interpolation.parent = this;
					if ((children [3] = m_rcb = (p_Interpolated_Verbatim_String_Mid_optional_set.m_rcb != null) ? new SyntaxTreeToken (p_Interpolated_Verbatim_String_Mid_optional_set.m_rcb) : null) != null) m_rcb.parent = this;
					if ((children [4] = m_Interpolated_Verbatim_String_Mid_optional = (p_Interpolated_Verbatim_String_Mid_optional_set.m_Interpolated_Verbatim_String_Mid_optional != null) ? new Interpolated_Verbatim_String_Mid_optional (p_Interpolated_Verbatim_String_Mid_optional_set.m_Interpolated_Verbatim_String_Mid_optional) : null) != null) m_Interpolated_Verbatim_String_Mid_optional.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "Interpolated_Verbatim_String_Mid_optional_set" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new Interpolated_Verbatim_String_Mid_optional_set (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_Interpolated_Verbatim_String_Mid_optional?.Dispose ();
				node.m_lcb?.Dispose ();
				node.m_verbatim_interpolation?.Dispose ();
				node.m_rcb?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule Interpolated-Verbatim-String-Mid-optional-set

		// Content changing function(s) associated with production(s) of syntax rule Interpolated-Verbatim-String-Mid-optional-set

		//
		// Content changing function associated with following production(s)
		// Interpolated-Verbatim-String-Mid-optional-set -> Interpolated-Verbatim-String-Mid-optional

		//

		public void change(Interpolated_Verbatim_String_Mid_optional p_Interpolated_Verbatim_String_Mid_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_Interpolated_Verbatim_String_Mid_optional_set_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_Interpolated_Verbatim_String_Mid_optional = p_Interpolated_Verbatim_String_Mid_optional;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// Interpolated-Verbatim-String-Mid-optional-set -> Interpolated-Verbatim-String-Mid-optional-set '{' verbatim_interpolation '}' Interpolated-Verbatim-String-Mid-optional

		//

		public void change(Interpolated_Verbatim_String_Mid_optional_set p_Interpolated_Verbatim_String_Mid_optional_set, SyntaxTreeToken p_token, verbatim_interpolation p_verbatim_interpolation, SyntaxTreeToken p_token_1, Interpolated_Verbatim_String_Mid_optional p_Interpolated_Verbatim_String_Mid_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_Interpolated_Verbatim_String_Mid_optional_set_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children [0] = m_Interpolated_Verbatim_String_Mid_optional_set = p_Interpolated_Verbatim_String_Mid_optional_set;
			children [1] = m_lcb = p_token;
			children [2] = m_verbatim_interpolation = p_verbatim_interpolation;
			children [3] = m_rcb = p_token_1;
			children [4] = m_Interpolated_Verbatim_String_Mid_optional = p_Interpolated_Verbatim_String_Mid_optional;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule Interpolated-Verbatim-String-Mid-optional-set
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_Interpolated_Verbatim_String_Mid_optional != null) && node.m_Interpolated_Verbatim_String_Mid_optional.checkInclusion (element) ||
					(node.m_lcb != null) && node.m_lcb.checkInclusion (element) ||
					(node.m_verbatim_interpolation != null) && node.m_verbatim_interpolation.checkInclusion (element) ||
					(node.m_rcb != null) && node.m_rcb.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule Interpolated-Verbatim-String-Mid-optional-set

		//
		// emit production tree node associated with any production of syntax rule Interpolated-Verbatim-String-Mid-optional-set
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_Interpolated_Verbatim_String_Mid_optional_set_1:
						// emit syntax tree node associated with production
						// Interpolated-Verbatim-String-Mid-optional-set: Interpolated-Verbatim-String-Mid-optional

						s += " " + node.m_Interpolated_Verbatim_String_Mid_optional.Emit (depth - 1);
						break;
					case production_kind.g_Interpolated_Verbatim_String_Mid_optional_set_2:
						// emit syntax tree node associated with production
						// Interpolated-Verbatim-String-Mid-optional-set: Interpolated-Verbatim-String-Mid-optional-set '{' verbatim_interpolation '}' Interpolated-Verbatim-String-Mid-optional

						s += " " + node.m_lcb.Emit (depth - 1);
						s += " " + node.m_verbatim_interpolation.Emit (depth - 1);
						s += " " + node.m_rcb.Emit (depth - 1);
						s += " " + node.m_Interpolated_Verbatim_String_Mid_optional.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule Interpolated-Verbatim-String-Mid-optional-set
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "Interpolated_Verbatim_String_Mid_optional_set (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_Interpolated_Verbatim_String_Mid_optional_set_1:
						// emit syntax tree node associated with production
						// Interpolated-Verbatim-String-Mid-optional-set: Interpolated-Verbatim-String-Mid-optional

						str += node.m_Interpolated_Verbatim_String_Mid_optional.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_Interpolated_Verbatim_String_Mid_optional_set_2:
						// emit syntax tree node associated with production
						// Interpolated-Verbatim-String-Mid-optional-set: Interpolated-Verbatim-String-Mid-optional-set '{' verbatim_interpolation '}' Interpolated-Verbatim-String-Mid-optional

						str += ' ';
						str += "lcb";
						str += ' ';
						str += node.m_verbatim_interpolation.EmitProductionTree (depth - 1);
						str += ' ';
						str += "rcb";
						str += ' ';
						str += node.m_Interpolated_Verbatim_String_Mid_optional.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule Interpolated-Verbatim-String-Mid-optional-set

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule Interpolated-Verbatim-String-Mid-optional-set with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					Interpolated_Verbatim_String_Mid_optional_set.production_kind kind = (Interpolated_Verbatim_String_Mid_optional_set.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case Interpolated_Verbatim_String_Mid_optional_set.production_kind.g_Interpolated_Verbatim_String_Mid_optional_set_1:
							// traverse syntax tree node associated with production
							// Interpolated-Verbatim-String-Mid-optional-set: Interpolated-Verbatim-String-Mid-optional

							node.m_Interpolated_Verbatim_String_Mid_optional.Visit (visitor, appData);
							break;
						case Interpolated_Verbatim_String_Mid_optional_set.production_kind.g_Interpolated_Verbatim_String_Mid_optional_set_2:
							// traverse syntax tree node associated with production
							// Interpolated-Verbatim-String-Mid-optional-set: Interpolated-Verbatim-String-Mid-optional-set '{' verbatim_interpolation '}' Interpolated-Verbatim-String-Mid-optional

							node.m_lcb.Visit (visitor, appData);
							node.m_verbatim_interpolation.Visit (visitor, appData);
							node.m_rcb.Visit (visitor, appData);
							node.m_Interpolated_Verbatim_String_Mid_optional.Visit (visitor, appData);
							break;
						}
					visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node, appData);
					return null;
				});
			visitor (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) this.kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			for (Interpolated_Verbatim_String_Mid_optional_set node = this; node != null; node = node.m_Interpolated_Verbatim_String_Mid_optional_set)
			{
				node.parent = parent;
				node.m_Interpolated_Verbatim_String_Mid_optional?.reparent (parent);
				node.m_lcb?.reparent (parent);
				node.m_verbatim_interpolation?.reparent (parent);
				node.m_rcb?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule Interpolated-Verbatim-String-Mid-optional-set
		//

		public void _init ()
		{
			m_Interpolated_Verbatim_String_Mid_optional = null;
			m_Interpolated_Verbatim_String_Mid_optional_set = null;
			m_lcb = null;
			m_verbatim_interpolation = null;
			m_rcb = null;
		}

		public delegate object IteratorDelegate (Interpolated_Verbatim_String_Mid_optional_set p_Interpolated_Verbatim_String_Mid_optional_set, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<Interpolated_Verbatim_String_Mid_optional_set> stack = new Stack<Interpolated_Verbatim_String_Mid_optional_set> ();
			Interpolated_Verbatim_String_Mid_optional_set p_Interpolated_Verbatim_String_Mid_optional_set;
			for (p_Interpolated_Verbatim_String_Mid_optional_set = this; p_Interpolated_Verbatim_String_Mid_optional_set != null; p_Interpolated_Verbatim_String_Mid_optional_set = p_Interpolated_Verbatim_String_Mid_optional_set.m_Interpolated_Verbatim_String_Mid_optional_set)
				stack.Push (p_Interpolated_Verbatim_String_Mid_optional_set);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule Interpolated-Verbatim-String-Mid-optional-set

		// counter of all nodes associated with syntax rule Interpolated-Verbatim-String-Mid-optional-set
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule Interpolated-Verbatim-String-Mid-optional-set
		[DataMember (Name = "m_Interpolated_Verbatim_String_Mid_optional")] public Interpolated_Verbatim_String_Mid_optional m_Interpolated_Verbatim_String_Mid_optional { get; private set; }
		[DataMember (Name = "m_Interpolated_Verbatim_String_Mid_optional_set")] public Interpolated_Verbatim_String_Mid_optional_set m_Interpolated_Verbatim_String_Mid_optional_set { get; private set; }
		[DataMember (Name = "m_lcb")] public SyntaxTreeToken m_lcb { get; private set; }
		[DataMember (Name = "m_verbatim_interpolation")] public verbatim_interpolation m_verbatim_interpolation { get; private set; }
		[DataMember (Name = "m_rcb")] public SyntaxTreeToken m_rcb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule Interpolated-Verbatim-String-Mid-optional-set

		// delegate function (callback) prototype associated with syntax rule Interpolated-Verbatim-String-Mid-optional-set
		public delegate bool Interpolated_Verbatim_String_Mid_optional_set_Callback (SyntaxTreeCallbackReason reason, Interpolated_Verbatim_String_Mid_optional_set.production_kind kind, Interpolated_Verbatim_String_Mid_optional_set p_Interpolated_Verbatim_String_Mid_optional_set);

		// event associated with syntax rule Interpolated-Verbatim-String-Mid-optional-set
		public event Interpolated_Verbatim_String_Mid_optional_set_Callback Interpolated_Verbatim_String_Mid_optional_set_Event;

		// event trigger associated with syntax rule Interpolated-Verbatim-String-Mid-optional-set
		public bool Raise_Interpolated_Verbatim_String_Mid_optional_set_Event (SyntaxTreeCallbackReason reason, Interpolated_Verbatim_String_Mid_optional_set.production_kind kind, Interpolated_Verbatim_String_Mid_optional_set p_Interpolated_Verbatim_String_Mid_optional_set)
		{
			bool? status = Interpolated_Verbatim_String_Mid_optional_set_Event?.Invoke (reason, kind, p_Interpolated_Verbatim_String_Mid_optional_set);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule Interpolated-Verbatim-String-Mid-optional-set
		//
		// traverse syntax tree node associated with any production of syntax rule Interpolated-Verbatim-String-Mid-optional-set
		//

		public void Traverse (Interpolated_Verbatim_String_Mid_optional_set p_Interpolated_Verbatim_String_Mid_optional_set)
		{
			if (p_Interpolated_Verbatim_String_Mid_optional_set.isLocked())
				return;
			if (Raise_Interpolated_Verbatim_String_Mid_optional_set_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (Interpolated_Verbatim_String_Mid_optional_set.production_kind) p_Interpolated_Verbatim_String_Mid_optional_set.kind, p_Interpolated_Verbatim_String_Mid_optional_set))
				p_Interpolated_Verbatim_String_Mid_optional_set.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					Interpolated_Verbatim_String_Mid_optional_set.production_kind kind = (Interpolated_Verbatim_String_Mid_optional_set.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_Interpolated_Verbatim_String_Mid_optional_set_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case Interpolated_Verbatim_String_Mid_optional_set.production_kind.g_Interpolated_Verbatim_String_Mid_optional_set_1:
								// traverse syntax tree node associated with production
								// Interpolated-Verbatim-String-Mid-optional-set: Interpolated-Verbatim-String-Mid-optional

								if (Raise_Interpolated_Verbatim_String_Mid_optional_set_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_Interpolated_Verbatim_String_Mid_optional);
								node.turn_inc ();
								Raise_Interpolated_Verbatim_String_Mid_optional_set_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case Interpolated_Verbatim_String_Mid_optional_set.production_kind.g_Interpolated_Verbatim_String_Mid_optional_set_2:
								// traverse syntax tree node associated with production
								// Interpolated-Verbatim-String-Mid-optional-set: Interpolated-Verbatim-String-Mid-optional-set '{' verbatim_interpolation '}' Interpolated-Verbatim-String-Mid-optional

								if (Raise_Interpolated_Verbatim_String_Mid_optional_set_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_Interpolated_Verbatim_String_Mid_optional_set_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_verbatim_interpolation);
								node.turn_inc ();
								if (Raise_Interpolated_Verbatim_String_Mid_optional_set_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_Interpolated_Verbatim_String_Mid_optional);
								node.turn_inc ();
								Raise_Interpolated_Verbatim_String_Mid_optional_set_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_Interpolated_Verbatim_String_Mid_optional_set_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_Interpolated_Verbatim_String_Mid_optional_set_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (Interpolated_Verbatim_String_Mid_optional_set.production_kind) p_Interpolated_Verbatim_String_Mid_optional_set.kind, p_Interpolated_Verbatim_String_Mid_optional_set);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule Interpolated-Verbatim-String-Mid-optional-set
		//

		public void TraverseCommon (Interpolated_Verbatim_String_Mid_optional_set p_Interpolated_Verbatim_String_Mid_optional_set)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_Interpolated_Verbatim_String_Mid_optional_set.kind, p_Interpolated_Verbatim_String_Mid_optional_set))
				p_Interpolated_Verbatim_String_Mid_optional_set.Iterate (null, (node, appData) =>
				{
					Interpolated_Verbatim_String_Mid_optional_set.production_kind kind = (Interpolated_Verbatim_String_Mid_optional_set.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case Interpolated_Verbatim_String_Mid_optional_set.production_kind.g_Interpolated_Verbatim_String_Mid_optional_set_1:
							// traverse syntax tree node associated with production
							// Interpolated-Verbatim-String-Mid-optional-set: Interpolated-Verbatim-String-Mid-optional

							TraverseCommon (node.m_Interpolated_Verbatim_String_Mid_optional);
							break;
						case Interpolated_Verbatim_String_Mid_optional_set.production_kind.g_Interpolated_Verbatim_String_Mid_optional_set_2:
							// traverse syntax tree node associated with production
							// Interpolated-Verbatim-String-Mid-optional-set: Interpolated-Verbatim-String-Mid-optional-set '{' verbatim_interpolation '}' Interpolated-Verbatim-String-Mid-optional

							TraverseCommon (node.m_lcb);
							TraverseCommon (node.m_verbatim_interpolation);
							TraverseCommon (node.m_rcb);
							TraverseCommon (node.m_Interpolated_Verbatim_String_Mid_optional);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_Interpolated_Verbatim_String_Mid_optional_set.kind, p_Interpolated_Verbatim_String_Mid_optional_set);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule Interpolated-Verbatim-String-Mid-optional-set

		//
		// create syntax tree node associated with production
		// Interpolated-Verbatim-String-Mid-optional-set: Interpolated-Verbatim-String-Mid-optional

		//

		public Interpolated_Verbatim_String_Mid_optional_set Interpolated_Verbatim_String_Mid_optional_set_1 (Interpolated_Verbatim_String_Mid_optional p_Interpolated_Verbatim_String_Mid_optional)
		{
			Interpolated_Verbatim_String_Mid_optional_set p_Interpolated_Verbatim_String_Mid_optional_set_ref = new Interpolated_Verbatim_String_Mid_optional_set(p_Interpolated_Verbatim_String_Mid_optional);
			p_Interpolated_Verbatim_String_Mid_optional.parent = p_Interpolated_Verbatim_String_Mid_optional_set_ref;
			Raise_Interpolated_Verbatim_String_Mid_optional_set_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, Interpolated_Verbatim_String_Mid_optional_set.production_kind.g_Interpolated_Verbatim_String_Mid_optional_set_1, p_Interpolated_Verbatim_String_Mid_optional_set_ref);
			return p_Interpolated_Verbatim_String_Mid_optional_set_ref;
		}

		//
		// create syntax tree node associated with production
		// Interpolated-Verbatim-String-Mid-optional-set: Interpolated-Verbatim-String-Mid-optional-set '{' verbatim_interpolation '}' Interpolated-Verbatim-String-Mid-optional

		//

		public Interpolated_Verbatim_String_Mid_optional_set Interpolated_Verbatim_String_Mid_optional_set_2 (Interpolated_Verbatim_String_Mid_optional_set p_Interpolated_Verbatim_String_Mid_optional_set, SyntaxTreeToken p_token, verbatim_interpolation p_verbatim_interpolation, SyntaxTreeToken p_token_1, Interpolated_Verbatim_String_Mid_optional p_Interpolated_Verbatim_String_Mid_optional)
		{
			Interpolated_Verbatim_String_Mid_optional_set p_Interpolated_Verbatim_String_Mid_optional_set_ref = new Interpolated_Verbatim_String_Mid_optional_set(p_Interpolated_Verbatim_String_Mid_optional_set, p_token, p_verbatim_interpolation, p_token_1, p_Interpolated_Verbatim_String_Mid_optional);
			p_Interpolated_Verbatim_String_Mid_optional_set.parent = p_Interpolated_Verbatim_String_Mid_optional_set_ref;
			p_token.parent = p_Interpolated_Verbatim_String_Mid_optional_set_ref;
			p_verbatim_interpolation.parent = p_Interpolated_Verbatim_String_Mid_optional_set_ref;
			p_token_1.parent = p_Interpolated_Verbatim_String_Mid_optional_set_ref;
			p_Interpolated_Verbatim_String_Mid_optional.parent = p_Interpolated_Verbatim_String_Mid_optional_set_ref;
			Raise_Interpolated_Verbatim_String_Mid_optional_set_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, Interpolated_Verbatim_String_Mid_optional_set.production_kind.g_Interpolated_Verbatim_String_Mid_optional_set_2, p_Interpolated_Verbatim_String_Mid_optional_set_ref);
			return p_Interpolated_Verbatim_String_Mid_optional_set_ref;
		}
		#endregion
	};
}
